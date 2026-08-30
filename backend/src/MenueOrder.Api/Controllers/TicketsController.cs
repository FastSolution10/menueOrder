using MediatR;
using MenueOrder.Application.Features.Tickets.DTOs;
using MenueOrder.Application.Features.Tickets.Commands.MarkReady;
using MenueOrder.Application.Features.Tickets.Commands.StartPreparing;
using MenueOrder.Application.Features.Tickets.Queries.GetTicketsByStation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MenueOrder.Api.Controllers;

/// <summary>The KDS board for one station. Every action is authorized per-station inside its handler.</summary>
[ApiController]
[Authorize(Policy = "AnyStaff")]
public class TicketsController : ControllerBase
{
    private readonly ISender _sender;

    public TicketsController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>Open tickets for a station (New/Preparing/Ready), oldest first.</summary>
    [HttpGet("api/v1/stations/{stationId:guid}/tickets")]
    [ProducesResponseType(typeof(List<TicketDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<TicketDto>>> GetByStation(Guid stationId, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetTicketsByStationQuery(stationId), cancellationToken);
        return Ok(result);
    }

    /// <summary>KDS "Start Preparing".</summary>
    [HttpPost("api/v1/tickets/{ticketId:guid}/start-preparing")]
    [ProducesResponseType(typeof(TicketDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TicketDto>> StartPreparing(Guid ticketId, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new StartPreparingCommand(ticketId), cancellationToken);
        return Ok(result);
    }

    /// <summary>KDS "Mark Ready" (or the manual Ready toggle for Printer-only stations).</summary>
    [HttpPost("api/v1/tickets/{ticketId:guid}/mark-ready")]
    [ProducesResponseType(typeof(TicketDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TicketDto>> MarkReady(Guid ticketId, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new MarkReadyCommand(ticketId), cancellationToken);
        return Ok(result);
    }
}
