using MediatR;
using MenueOrder.Api.Contracts;
using MenueOrder.Application.Features.Staff.DTOs;
using MenueOrder.Application.Features.Staff.Commands.ResetStaffUserPassword;
using MenueOrder.Application.Features.Staff.Commands.UpdateStaffUserRoles;
using MenueOrder.Application.Features.Staff.Commands.UpdateStaffUserStatus;
using MenueOrder.Application.Features.Staff.Queries.GetStaffUserById;
using MenueOrder.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MenueOrder.Api.Controllers;

/// <summary>Manages an individual staff user: viewing, editing role/branches, suspending, and password resets.</summary>
[ApiController]
[Route("api/v1/staff-users")]
[Authorize(Policy = "OwnerOrAdmin")]
public class StaffUsersController : ControllerBase
{
    private readonly ISender _sender;

    public StaffUsersController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>Gets a single staff user by id.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(StaffUserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StaffUserDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetStaffUserByIdQuery(id), cancellationToken);
        return Ok(result);
    }

    /// <summary>Edits a staff user's role, branch(es), and (Kitchen-only) station(s).</summary>
    [HttpPut("{id:guid}/roles")]
    [ProducesResponseType(typeof(StaffUserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StaffUserDto>> UpdateRoles(Guid id, [FromBody] UpdateStaffUserRolesRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateStaffUserRolesCommand(id, request.Role, request.BranchIds, request.StationIds ?? new List<Guid>());
        var result = await _sender.Send(command, cancellationToken);
        return Ok(result);
    }

    /// <summary>Suspends or reactivates a staff user, immediately revoking their session on suspend.</summary>
    [HttpPatch("{id:guid}/status")]
    [ProducesResponseType(typeof(StaffUserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StaffUserDto>> UpdateStatus(Guid id, [FromBody] StaffUserStatusRequest request, CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<StaffUserStatus>(request.Status, ignoreCase: true, out var status))
        {
            return ValidationProblem($"'{request.Status}' is not a valid staff user status.");
        }

        var result = await _sender.Send(new UpdateStaffUserStatusCommand(id, status), cancellationToken);
        return Ok(result);
    }

    /// <summary>Resets a staff user's password to a new temporary one, returned once in the response.</summary>
    [HttpPost("{id:guid}/reset-password")]
    [ProducesResponseType(typeof(StaffUserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StaffUserDto>> ResetPassword(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new ResetStaffUserPasswordCommand(id), cancellationToken);
        return Ok(result);
    }
}
