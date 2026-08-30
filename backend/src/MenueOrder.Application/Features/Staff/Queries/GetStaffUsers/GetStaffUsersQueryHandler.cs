using AutoMapper;
using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Staff.DTOs;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Staff.Queries.GetStaffUsers;

public class GetStaffUsersQueryHandler : IRequestHandler<GetStaffUsersQuery, PagedResult<StaffUserDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUser _currentUser;
    private readonly IMapper _mapper;

    public GetStaffUsersQueryHandler(IApplicationDbContext context, ICurrentUser currentUser, IMapper mapper)
    {
        _context = context;
        _currentUser = currentUser;
        _mapper = mapper;
    }

    public async Task<PagedResult<StaffUserDto>> Handle(GetStaffUsersQuery request, CancellationToken cancellationToken)
    {
        if (_currentUser.RestaurantId != request.RestaurantId)
        {
            throw new ForbiddenException("You cannot view staff for a different restaurant.");
        }

        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);

        var query = _context.StaffUsers.AsNoTracking()
            .Where(u => u.RestaurantId == request.RestaurantId);

        if (!_currentUser.HasRole(Role.Owner))
        {
            // A plain Admin only ever sees staff who share at least one of their managed branches.
            var adminBranchIds = _currentUser.Assignments
                .Where(a => a.Role == Role.Admin && a.BranchId.HasValue)
                .Select(a => a.BranchId!.Value)
                .ToList();
            query = query.Where(u => u.Assignments.Any(a => a.BranchId.HasValue && adminBranchIds.Contains(a.BranchId.Value)));
        }

        if (request.BranchId.HasValue)
        {
            var branchId = request.BranchId.Value;
            query = query.Where(u => u.Assignments.Any(a => a.BranchId == branchId));
        }

        query = query.OrderBy(u => u.Name);

        var totalCount = await query.CountAsync(cancellationToken);
        var users = await query
            .Include(u => u.Assignments).ThenInclude(a => a.Branch)
            .Include(u => u.Assignments).ThenInclude(a => a.Stations)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<StaffUserDto>
        {
            Items = users.Select(u => _mapper.Map<StaffUserDto>(u)).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
        };
    }
}
