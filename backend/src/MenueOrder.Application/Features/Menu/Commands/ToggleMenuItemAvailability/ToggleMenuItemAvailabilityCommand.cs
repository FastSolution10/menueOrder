using MediatR;
using MenueOrder.Application.Features.Menu.DTOs;

namespace MenueOrder.Application.Features.Menu.Commands.ToggleMenuItemAvailability;

/// <summary>The quick "86 it" toggle — flips between Available and Temporarily Unavailable only.</summary>
public record ToggleMenuItemAvailabilityCommand(Guid ItemId) : IRequest<MenuItemDto>;
