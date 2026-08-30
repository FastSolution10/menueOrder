using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Restaurants.DTOs;

namespace MenueOrder.Application.Features.Restaurants.Queries.GetRestaurants;

public record GetRestaurantsQuery(int Page = 1, int PageSize = 20) : IRequest<PagedResult<RestaurantDto>>;
