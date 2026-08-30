using MediatR;
using MenueOrder.Application.Features.Menu.DTOs;
using MenueOrder.Domain.Enums;

namespace MenueOrder.Application.Features.Menu.Commands.UpdateMenuItem;

public record UpdateMenuItemCommand(
    Guid ItemId,
    Guid CategoryId,
    string Name,
    string? Description,
    string? PhotoUrl,
    decimal Price,
    MenuItemAvailability Availability,
    Guid? StationId,
    List<Guid> ModifierGroupIds) : IRequest<MenuItemDto>;
