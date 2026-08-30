using MediatR;
using MenueOrder.Api.Contracts;
using MenueOrder.Application.Features.Staff.DTOs;
using MenueOrder.Application.Features.Staff.Commands.UpdateStation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MenueOrder.Api.Controllers;

/// <summary>Single-station operations. Owner/Admin only.</summary>
[ApiController]
[Route("api/v1/stations")]
[Authorize(Policy = "OwnerOrAdmin")]
public class StationController : ControllerBase
{
    private readonly ISender _sender;

    public StationController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>Renames a station or changes its output mode (KDS / Printer / Both).</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(StationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StationDto>> Update(Guid id, [FromBody] UpdateStationRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new UpdateStationCommand(id, request.Name, request.OutputMode), cancellationToken);
        return Ok(result);
    }
}
