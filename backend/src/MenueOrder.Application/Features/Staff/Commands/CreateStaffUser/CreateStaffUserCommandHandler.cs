using AutoMapper;
using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Staff.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using MenueOrder.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Staff.Commands.CreateStaffUser;

public class CreateStaffUserCommandHandler : IRequestHandler<CreateStaffUserCommand, StaffUserDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IRepository<StaffUser> _staffUserRepository;
    private readonly ICurrentUser _currentUser;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IMapper _mapper;

    public CreateStaffUserCommandHandler(
        IApplicationDbContext context,
        IRepository<StaffUser> staffUserRepository,
        ICurrentUser currentUser,
        IPasswordHasher passwordHasher,
        IMapper mapper)
    {
        _context = context;
        _staffUserRepository = staffUserRepository;
        _currentUser = currentUser;
        _passwordHasher = passwordHasher;
        _mapper = mapper;
    }

    public async Task<StaffUserDto> Handle(CreateStaffUserCommand request, CancellationToken cancellationToken)
    {
        if (_currentUser.RestaurantId != request.RestaurantId)
        {
            throw new ForbiddenException("You cannot manage staff for a different restaurant.");
        }

        if (request.Role == Role.Admin && !_currentUser.HasRole(Role.Owner))
        {
            throw new ForbiddenException("Only the Owner can create Admin accounts.");
        }

        if (request.Role is Role.Captain or Role.Kitchen
            && !_currentUser.HasRole(Role.Owner)
            && !request.BranchIds.All(b => _currentUser.HasRoleForBranch(Role.Admin, b)))
        {
            throw new ForbiddenException("You can only create Captain/Kitchen accounts for branches you manage.");
        }

        var branches = await _context.Branches
            .Where(b => request.BranchIds.Contains(b.Id) && b.RestaurantId == request.RestaurantId)
            .ToListAsync(cancellationToken);
        if (branches.Count != request.BranchIds.Distinct().Count())
        {
            throw new NotFoundException(nameof(Branch), string.Join(",", request.BranchIds));
        }

        if (request.Role == Role.Kitchen)
        {
            var branchId = request.BranchIds[0];
            var stationCount = await _context.Stations
                .CountAsync(s => request.StationIds.Contains(s.Id) && s.BranchId == branchId, cancellationToken);
            if (stationCount != request.StationIds.Distinct().Count())
            {
                throw new NotFoundException(nameof(Station), string.Join(",", request.StationIds));
            }
        }

        var email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim().ToLowerInvariant();
        var phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim();

        var conflict = await _context.StaffUsers.AnyAsync(u =>
            u.RestaurantId == request.RestaurantId &&
            ((email != null && u.Email == email) || (phone != null && u.Phone == phone)),
            cancellationToken);
        if (conflict)
        {
            throw new ConflictException("A staff user with this email or phone already exists.");
        }

        var temporaryPassword = TemporaryPasswordGenerator.Generate();

        var staffUser = new StaffUser
        {
            RestaurantId = request.RestaurantId,
            Name = request.Name,
            Email = email,
            Phone = phone,
            PasswordHash = _passwordHasher.Hash(temporaryPassword),
            Status = Domain.Enums.StaffUserStatus.Active,
        };

        if (request.Role == Role.Admin)
        {
            foreach (var branch in branches)
            {
                staffUser.Assignments.Add(new StaffAssignment { Role = Role.Admin, BranchId = branch.Id, Branch = branch });
            }
        }
        else
        {
            var assignment = new StaffAssignment { Role = request.Role, BranchId = branches[0].Id, Branch = branches[0] };
            if (request.Role == Role.Kitchen)
            {
                var stations = await _context.Stations
                    .Where(s => request.StationIds.Contains(s.Id))
                    .ToListAsync(cancellationToken);
                assignment.Stations = stations;
            }

            staffUser.Assignments.Add(assignment);
        }

        await _staffUserRepository.AddAsync(staffUser, cancellationToken);
        await _staffUserRepository.SaveChangesAsync(cancellationToken);

        var dto = _mapper.Map<StaffUserDto>(staffUser);
        dto.TemporaryPassword = temporaryPassword;
        return dto;
    }
}
