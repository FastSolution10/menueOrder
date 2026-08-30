using MediatR;
using MenueOrder.Api.Contracts;
using MenueOrder.Application.Features.Orders.DTOs;
using MenueOrder.Application.Features.Orders.Commands.SubmitManualOrder;
using MenueOrder.Application.Features.Sessions.DTOs;
using MenueOrder.Application.Features.Sessions.Commands.CreateManualCustomerSession;
using MenueOrder.Application.Features.Sessions.Queries.GetTableSessionById;
using MenueOrder.Application.Features.Sessions.Queries.GetTableSessionsByBranch;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MenueOrder.Api.Controllers;

/// <summary>Staff-facing Table Session Monitor. Reads: any staff. Manual session: Owner/Admin/Captain.</summary>
[ApiController]
[Authorize(Policy = "AnyStaff")]
public class TableSessionsController : ControllerBase
{
    private readonly ISender _sender;

    public TableSessionsController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>Lists a branch's active tables with their live customer session counts.</summary>
    [HttpGet("api/v1/branches/{branchId:guid}/table-sessions")]
    [ProducesResponseType(typeof(List<TableSessionSummaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<TableSessionSummaryDto>>> GetByBranch(Guid branchId, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetTableSessionsByBranchQuery(branchId), cancellationToken);
        return Ok(result);
    }

    /// <summary>Drill-in: one table session's customer sessions.</summary>
    [HttpGet("api/v1/table-sessions/{id:guid}")]
    [ProducesResponseType(typeof(TableSessionDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TableSessionDetailDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetTableSessionByIdQuery(id), cancellationToken);
        return Ok(result);
    }

    /// <summary>Captain places a customer's device-free / off-site fallback session.</summary>
    [HttpPost("api/v1/branches/{branchId:guid}/tables/{tableId:guid}/manual-session")]
    [ProducesResponseType(typeof(ScanResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ScanResultDto>> CreateManualSession(Guid branchId, Guid tableId, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new CreateManualCustomerSessionCommand(tableId), cancellationToken);
        return Ok(result);
    }

    /// <summary>Captain submits an order on behalf of one customer session (Manual Ordering).</summary>
    [HttpPost("api/v1/customer-sessions/{customerSessionId:guid}/manual-order")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<OrderDto>> SubmitManualOrder(Guid customerSessionId, [FromBody] SubmitManualOrderRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new SubmitManualOrderCommand(customerSessionId, request.Lines), cancellationToken);
        return Ok(result);
    }
}
