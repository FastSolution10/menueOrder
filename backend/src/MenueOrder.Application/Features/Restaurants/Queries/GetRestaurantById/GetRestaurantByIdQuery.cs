using MediatR;
using MenueOrder.Application.Features.Restaurants.DTOs;

namespace MenueOrder.Application.Features.Restaurants.Queries.GetRestaurantById;

public record GetRestaurantByIdQuery(Guid Id) : IRequest<RestaurantDto>;
