using MediatR;
using MenueOrder.Application.Features.Menu.DTOs;

namespace MenueOrder.Application.Features.Menu.Commands.CreateMenuItem;

public record CreateMenuItemCommand(
    Guid BranchId,
    Guid CategoryId,
    string Name,
    string? Description,
    string? PhotoUrl,
    decimal Price,
    Guid? StationId,
    List<Guid> ModifierGroupIds) : IRequest<MenuItemDto>;
