using MediatR;
using MenueOrder.Application.Features.Restaurants.DTOs;

namespace MenueOrder.Application.Features.Restaurants.Commands.UpdateRestaurant;

public record UpdateRestaurantCommand(
    Guid Id,
    string Name,
    string? LegalName,
    string? LogoUrl,
    string DefaultCurrency) : IRequest<RestaurantDto>;
