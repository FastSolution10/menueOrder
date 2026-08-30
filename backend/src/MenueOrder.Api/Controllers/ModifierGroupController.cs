using MediatR;
using MenueOrder.Api.Contracts;
using MenueOrder.Application.Features.Menu.DTOs;
using MenueOrder.Application.Features.Menu.Commands.UpdateModifierGroup;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MenueOrder.Api.Controllers;

/// <summary>Single modifier group operations. Owner/Admin only.</summary>
[ApiController]
[Route("api/v1/modifier-groups")]
[Authorize(Policy = "OwnerOrAdmin")]
public class ModifierGroupController : ControllerBase
{
    private readonly ISender _sender;

    public ModifierGroupController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>Saves the group's fields and its full modifier row list (add/edit/remove in one call).</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ModifierGroupDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ModifierGroupDto>> Update(Guid id, [FromBody] ModifierGroupRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateModifierGroupCommand(id, request.Name, request.SelectionType, request.MaxQuantity, request.Modifiers);
        var result = await _sender.Send(command, cancellationToken);
        return Ok(result);
    }
}
