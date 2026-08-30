using MediatR;
using MenueOrder.Api.Contracts;
using MenueOrder.Application.Features.Menu.DTOs;
using MenueOrder.Application.Features.Menu.Commands.CreateModifierGroup;
using MenueOrder.Application.Features.Menu.Queries.GetModifierGroupsByBranch;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MenueOrder.Api.Controllers;

/// <summary>Branch-scoped modifier group list, reusable across items. Reads: any staff. Writes: Owner/Admin only.</summary>
[ApiController]
[Route("api/v1/branches/{branchId:guid}/modifier-groups")]
[Authorize(Policy = "AnyStaff")]
public class ModifierGroupsController : ControllerBase
{
    private readonly ISender _sender;

    public ModifierGroupsController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>Lists a branch's modifier groups, for the Item Editor's "attach existing" picker.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<ModifierGroupDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ModifierGroupDto>>> GetByBranch(Guid branchId, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetModifierGroupsByBranchQuery(branchId), cancellationToken);
        return Ok(result);
    }

    /// <summary>Creates a modifier group with its initial rows.</summary>
    [HttpPost]
    [Authorize(Policy = "OwnerOrAdmin")]
    [ProducesResponseType(typeof(ModifierGroupDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ModifierGroupDto>> Create(Guid branchId, [FromBody] ModifierGroupRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateModifierGroupCommand(branchId, request.Name, request.SelectionType, request.MaxQuantity, request.Modifiers);
        var result = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetByBranch), new { branchId }, result);
    }
}
