using MediatR;
using MenueOrder.Api.Contracts;
using MenueOrder.Application.Features.Menu.DTOs;
using MenueOrder.Application.Features.Menu.Commands.DeleteMenuItem;
using MenueOrder.Application.Features.Menu.Commands.ToggleMenuItemAvailability;
using MenueOrder.Application.Features.Menu.Commands.UpdateMenuItem;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MenueOrder.Api.Controllers;

/// <summary>Single-item operations.</summary>
[ApiController]
[Route("api/v1/menu-items")]
[Authorize(Policy = "AnyStaff")]
public class MenuItemController : ControllerBase
{
    private readonly ISender _sender;

    public MenuItemController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>Full item update from the Item Editor. Owner/Admin only.</summary>
    [HttpPut("{id:guid}")]
    [Authorize(Policy = "OwnerOrAdmin")]
    [ProducesResponseType(typeof(MenuItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MenuItemDto>> Update(Guid id, [FromBody] UpdateMenuItemRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateMenuItemCommand(
            id,
            request.CategoryId,
            request.Name,
            request.Description,
            request.PhotoUrl,
            request.Price,
            request.Availability,
            request.StationId,
            request.ModifierGroupIds);
        var result = await _sender.Send(command, cancellationToken);
        return Ok(result);
    }

    /// <summary>The quick 86 toggle (Available &lt;-&gt; Temporarily Unavailable). Owner/Admin/Captain.</summary>
    [HttpPost("{id:guid}/toggle-availability")]
    [ProducesResponseType(typeof(MenuItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MenuItemDto>> ToggleAvailability(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new ToggleMenuItemAvailabilityCommand(id), cancellationToken);
        return Ok(result);
    }

    /// <summary>Deletes an item. Owner/Admin only.</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "OwnerOrAdmin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteMenuItemCommand(id), cancellationToken);
        return NoContent();
    }
}
