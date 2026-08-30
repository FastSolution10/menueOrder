using MediatR;
using MenueOrder.Application.Features.Restaurants.DTOs;

namespace MenueOrder.Application.Features.Restaurants.Commands.CreateRestaurant;

public record CreateRestaurantCommand(
    string Name,
    string? LegalName,
    string? LogoUrl,
    string DefaultCurrency) : IRequest<RestaurantDto>;
