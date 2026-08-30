using AutoMapper;
using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Staff.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Staff.Queries.GetStaffUserById;

public class GetStaffUserByIdQueryHandler : IRequestHandler<GetStaffUserByIdQuery, StaffUserDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUser _currentUser;
    private readonly IMapper _mapper;

    public GetStaffUserByIdQueryHandler(IApplicationDbContext context, ICurrentUser currentUser, IMapper mapper)
    {
        _context = context;
        _currentUser = currentUser;
        _mapper = mapper;
    }

    public async Task<StaffUserDto> Handle(GetStaffUserByIdQuery request, CancellationToken cancellationToken)
    {
        var staffUser = await _context.StaffUsers.AsNoTracking()
            .Include(u => u.Assignments).ThenInclude(a => a.Branch)
            .Include(u => u.Assignments).ThenInclude(a => a.Stations)
            .FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(StaffUser), request.Id);

        if (_currentUser.RestaurantId != staffUser.RestaurantId)
        {
            throw new ForbiddenException("You cannot view staff for a different restaurant.");
        }

        if (!_currentUser.HasRole(Role.Owner))
        {
            var branchIds = staffUser.Assignments.Where(a => a.BranchId.HasValue).Select(a => a.BranchId!.Value);
            if (!branchIds.Any(b => _currentUser.HasRoleForBranch(Role.Admin, b)))
            {
                throw new ForbiddenException("You can only view staff within branches you manage.");
            }
        }

        return _mapper.Map<StaffUserDto>(staffUser);
    }
}
