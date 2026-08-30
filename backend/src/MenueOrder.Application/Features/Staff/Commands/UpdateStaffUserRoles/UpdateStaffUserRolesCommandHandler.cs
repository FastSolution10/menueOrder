using AutoMapper;
using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Staff.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Staff.Commands.UpdateStaffUserRoles;

public class UpdateStaffUserRolesCommandHandler : IRequestHandler<UpdateStaffUserRolesCommand, StaffUserDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUser _currentUser;
    private readonly IMapper _mapper;

    public UpdateStaffUserRolesCommandHandler(IApplicationDbContext context, ICurrentUser currentUser, IMapper mapper)
    {
        _context = context;
        _currentUser = currentUser;
        _mapper = mapper;
    }

    public async Task<StaffUserDto> Handle(UpdateStaffUserRolesCommand request, CancellationToken cancellationToken)
    {
        var staffUser = await _context.StaffUsers
            .Include(u => u.Assignments).ThenInclude(a => a.Stations)
            .FirstOrDefaultAsync(u => u.Id == request.StaffUserId, cancellationToken)
            ?? throw new NotFoundException(nameof(StaffUser), request.StaffUserId);

        if (staffUser.Assignments.Any(a => a.Role == Role.Owner))
        {
            throw new ForbiddenException("Owner accounts cannot be edited from the staff user list.");
        }

        if (_currentUser.RestaurantId != staffUser.RestaurantId)
        {
            throw new ForbiddenException("You cannot manage staff for a different restaurant.");
        }

        if (!_currentUser.HasRole(Role.Owner)
            && (request.Role == Role.Admin || staffUser.Assignments.Any(a => a.Role == Role.Admin)))
        {
            throw new ForbiddenException("Only the Owner can assign or edit the Admin role.");
        }

        if (request.Role is Role.Captain or Role.Kitchen
            && !_currentUser.HasRole(Role.Owner)
            && !request.BranchIds.All(b => _currentUser.HasRoleForBranch(Role.Admin, b)))
        {
            throw new ForbiddenException("You can only manage Captain/Kitchen accounts for branches you manage.");
        }

        // An Admin without Owner rights must also already manage every branch this user is currently assigned to,
        // so they cannot use this endpoint to reach into a branch they don't control.
        if (!_currentUser.HasRole(Role.Owner))
        {
            var currentBranchIds = staffUser.Assignments.Where(a => a.BranchId.HasValue).Select(a => a.BranchId!.Value);
            if (!currentBranchIds.All(b => _currentUser.HasRoleForBranch(Role.Admin, b)))
            {
                throw new ForbiddenException("You can only manage staff within branches you manage.");
            }
        }

        var branches = await _context.Branches
            .Where(b => request.BranchIds.Contains(b.Id) && b.RestaurantId == staffUser.RestaurantId)
            .ToListAsync(cancellationToken);
        if (branches.Count != request.BranchIds.Distinct().Count())
        {
            throw new NotFoundException(nameof(Branch), string.Join(",", request.BranchIds));
        }

        List<Station> stations = new();
        if (request.Role == Role.Kitchen)
        {
            stations = await _context.Stations
                .Where(s => request.StationIds.Contains(s.Id) && s.BranchId == branches[0].Id)
                .ToListAsync(cancellationToken);
            if (stations.Count != request.StationIds.Distinct().Count())
            {
                throw new NotFoundException(nameof(Station), string.Join(",", request.StationIds));
            }
        }

        _context.StaffAssignments.RemoveRange(staffUser.Assignments);
        staffUser.Assignments.Clear();

        if (request.Role == Role.Admin)
        {
            foreach (var branch in branches)
            {
                staffUser.Assignments.Add(new StaffAssignment { Role = Role.Admin, BranchId = branch.Id, Branch = branch });
            }
        }
        else
        {
            staffUser.Assignments.Add(new StaffAssignment
            {
                Role = request.Role,
                BranchId = branches[0].Id,
                Branch = branches[0],
                Stations = stations,
            });
        }

        await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<StaffUserDto>(staffUser);
    }
}
