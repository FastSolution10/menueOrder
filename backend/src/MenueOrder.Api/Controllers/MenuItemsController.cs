using MediatR;
using MenueOrder.Api.Contracts;
using MenueOrder.Application.Features.Menu.DTOs;
using MenueOrder.Application.Features.Menu.Commands.CreateMenuItem;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MenueOrder.Api.Controllers;

/// <summary>Creates items for a branch. Owner/Admin only.</summary>
[ApiController]
[Route("api/v1/branches/{branchId:guid}/menu-items")]
[Authorize(Policy = "OwnerOrAdmin")]
public class MenuItemsController : ControllerBase
{
    private readonly ISender _sender;

    public MenuItemsController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>Creates a new item, defaulting to Available.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(MenuItemDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MenuItemDto>> Create(Guid branchId, [FromBody] CreateMenuItemRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateMenuItemCommand(
            branchId,
            request.CategoryId,
            request.Name,
            request.Description,
            request.PhotoUrl,
            request.Price,
            request.StationId,
            request.ModifierGroupIds);
        var result = await _sender.Send(command, cancellationToken);
        return CreatedAtAction("GetItems", "MenuCategory", new { categoryId = request.CategoryId }, result);
    }
}
