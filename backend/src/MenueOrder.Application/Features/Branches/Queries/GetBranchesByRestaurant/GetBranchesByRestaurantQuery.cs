using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Branches.DTOs;

namespace MenueOrder.Application.Features.Branches.Queries.GetBranchesByRestaurant;

public record GetBranchesByRestaurantQuery(Guid RestaurantId, int Page = 1, int PageSize = 20) : IRequest<PagedResult<BranchDto>>;
