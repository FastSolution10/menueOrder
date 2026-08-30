using MediatR;
using MenueOrder.Api.Contracts;
using MenueOrder.Application.Features.Menu.DTOs;
using MenueOrder.Application.Features.Menu.Commands.DeleteMenuCategory;
using MenueOrder.Application.Features.Menu.Commands.UpdateMenuCategory;
using MenueOrder.Application.Features.Menu.Queries.GetMenuItemsByCategory;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MenueOrder.Api.Controllers;

/// <summary>Single-category operations, and the item list within a category.</summary>
[ApiController]
[Route("api/v1/menu-categories")]
[Authorize(Policy = "AnyStaff")]
public class MenuCategoryController : ControllerBase
{
    private readonly ISender _sender;

    public MenuCategoryController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>Lists the items within a category.</summary>
    [HttpGet("{categoryId:guid}/items")]
    [ProducesResponseType(typeof(List<MenuItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<MenuItemDto>>> GetItems(Guid categoryId, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetMenuItemsByCategoryQuery(categoryId), cancellationToken);
        return Ok(result);
    }

    /// <summary>Renames a category.</summary>
    [HttpPut("{id:guid}")]
    [Authorize(Policy = "OwnerOrAdmin")]
    [ProducesResponseType(typeof(MenuCategoryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MenuCategoryDto>> Update(Guid id, [FromBody] MenuCategoryRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new UpdateMenuCategoryCommand(id, request.Name), cancellationToken);
        return Ok(result);
    }

    /// <summary>Deletes a category — blocked if it still has items.</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "OwnerOrAdmin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteMenuCategoryCommand(id), cancellationToken);
        return NoContent();
    }
}
