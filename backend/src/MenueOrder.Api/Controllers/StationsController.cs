using MediatR;
using MenueOrder.Api.Contracts;
using MenueOrder.Application.Features.Staff.DTOs;
using MenueOrder.Application.Features.Staff.Commands.CreateStation;
using MenueOrder.Application.Features.Staff.Queries.GetStationsByBranch;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MenueOrder.Api.Controllers;

// TODO(Feature 08): grow into full station management (OutputMode, printer config).
/// <summary>Minimal station list used by the Kitchen role's station picker in the Add/Edit User dialog.</summary>
[ApiController]
[Route("api/v1/branches/{branchId:guid}/stations")]
[Authorize(Policy = "OwnerOrAdmin")]
public class StationsController : ControllerBase
{
    private readonly ISender _sender;

    public StationsController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>Lists the stations configured for a branch.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<StationDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<StationDto>>> GetByBranch(Guid branchId, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetStationsByBranchQuery(branchId), cancellationToken);
        return Ok(result);
    }

    /// <summary>Creates a station for a branch.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(StationDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StationDto>> Create(Guid branchId, [FromBody] CreateStationRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new CreateStationCommand(branchId, request.Name), cancellationToken);
        return CreatedAtAction(nameof(GetByBranch), new { branchId }, result);
    }
}
