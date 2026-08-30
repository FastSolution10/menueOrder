using MediatR;
using MenueOrder.Api.Contracts;
using MenueOrder.Application.Features.Menu.DTOs;
using MenueOrder.Application.Features.Menu.Commands.CreateMenuCategory;
using MenueOrder.Application.Features.Menu.Commands.ReorderMenuCategories;
using MenueOrder.Application.Features.Menu.Queries.GetMenuCategoriesByBranch;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MenueOrder.Api.Controllers;

/// <summary>Branch-scoped menu category list. Reads: any staff. Writes: Owner/Admin only.</summary>
[ApiController]
[Route("api/v1/branches/{branchId:guid}/menu-categories")]
[Authorize(Policy = "AnyStaff")]
public class MenuCategoriesController : ControllerBase
{
    private readonly ISender _sender;

    public MenuCategoriesController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>Lists a branch's categories, ordered by sort order.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<MenuCategoryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<MenuCategoryDto>>> GetByBranch(Guid branchId, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetMenuCategoriesByBranchQuery(branchId), cancellationToken);
        return Ok(result);
    }

    /// <summary>Creates a new category, appended to the end of the sort order.</summary>
    [HttpPost]
    [Authorize(Policy = "OwnerOrAdmin")]
    [ProducesResponseType(typeof(MenuCategoryDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MenuCategoryDto>> Create(Guid branchId, [FromBody] MenuCategoryRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new CreateMenuCategoryCommand(branchId, request.Name), cancellationToken);
        return CreatedAtAction(nameof(GetByBranch), new { branchId }, result);
    }

    /// <summary>Persists a new drag-to-reorder sequence for every category in the branch.</summary>
    [HttpPost("reorder")]
    [Authorize(Policy = "OwnerOrAdmin")]
    [ProducesResponseType(typeof(List<MenuCategoryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<List<MenuCategoryDto>>> Reorder(Guid branchId, [FromBody] ReorderMenuCategoriesRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new ReorderMenuCategoriesCommand(branchId, request.OrderedCategoryIds), cancellationToken);
        return Ok(result);
    }
}
