using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Staff.DTOs;

namespace MenueOrder.Application.Features.Staff.Queries.GetStaffUsers;

public record GetStaffUsersQuery(Guid RestaurantId, Guid? BranchId = null, int Page = 1, int PageSize = 20) : IRequest<PagedResult<StaffUserDto>>;
