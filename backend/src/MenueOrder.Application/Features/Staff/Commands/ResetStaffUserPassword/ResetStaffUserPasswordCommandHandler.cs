using AutoMapper;
using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Staff.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Staff.Commands.ResetStaffUserPassword;

public class ResetStaffUserPasswordCommandHandler : IRequestHandler<ResetStaffUserPasswordCommand, StaffUserDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUser _currentUser;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IMapper _mapper;

    public ResetStaffUserPasswordCommandHandler(
        IApplicationDbContext context,
        ICurrentUser currentUser,
        IPasswordHasher passwordHasher,
        IMapper mapper)
    {
        _context = context;
        _currentUser = currentUser;
        _passwordHasher = passwordHasher;
        _mapper = mapper;
    }

    public async Task<StaffUserDto> Handle(ResetStaffUserPasswordCommand request, CancellationToken cancellationToken)
    {
        var staffUser = await _context.StaffUsers
            .Include(u => u.Assignments).ThenInclude(a => a.Stations)
            .FirstOrDefaultAsync(u => u.Id == request.StaffUserId, cancellationToken)
            ?? throw new NotFoundException(nameof(StaffUser), request.StaffUserId);

        if (staffUser.Assignments.Any(a => a.Role == Role.Owner))
        {
            throw new ForbiddenException("Owner accounts cannot be reset from the staff user list.");
        }

        if (_currentUser.RestaurantId != staffUser.RestaurantId)
        {
            throw new ForbiddenException("You cannot manage staff for a different restaurant.");
        }

        if (!_currentUser.HasRole(Role.Owner))
        {
            if (staffUser.Assignments.Any(a => a.Role == Role.Admin))
            {
                throw new ForbiddenException("Only the Owner can manage Admin accounts.");
            }

            var branchIds = staffUser.Assignments.Where(a => a.BranchId.HasValue).Select(a => a.BranchId!.Value);
            if (!branchIds.Any(b => _currentUser.HasRoleForBranch(Role.Admin, b)))
            {
                throw new ForbiddenException("You can only manage staff within branches you manage.");
            }
        }

        var temporaryPassword = TemporaryPasswordGenerator.Generate();
        staffUser.PasswordHash = _passwordHasher.Hash(temporaryPassword);
        staffUser.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        var dto = _mapper.Map<StaffUserDto>(staffUser);
        dto.TemporaryPassword = temporaryPassword;
        return dto;
    }
}
