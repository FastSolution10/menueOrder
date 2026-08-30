using MediatR;
using MenueOrder.Api.Contracts;
using MenueOrder.Application.Features.Approvals.DTOs;
using MenueOrder.Application.Features.Approvals.Commands.ApproveAllForTable;
using MenueOrder.Application.Features.Approvals.Commands.ApproveOrderItem;
using MenueOrder.Application.Features.Approvals.Commands.RejectOrderItem;
using MenueOrder.Application.Features.Approvals.Queries.GetApprovalQueue;
using MenueOrder.Application.Features.Orders.DTOs;
using MenueOrder.Application.Features.Orders.Commands.CancelOrderItem;
using MenueOrder.Application.Features.Orders.Commands.MarkOrderItemServed;
using MenueOrder.Application.Features.Orders.Commands.ModifyOrderItemQuantity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MenueOrder.Api.Controllers;

/// <summary>Captain Approval Queue. Every action is authorized per-branch inside its handler (Owner/Admin/Captain).</summary>
[ApiController]
[Authorize(Policy = "AnyStaff")]
public class ApprovalsController : ControllerBase
{
    private readonly ISender _sender;

    public ApprovalsController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>Pending items for a branch, oldest first — pass tableId to scope to one table's drill-in.</summary>
    [HttpGet("api/v1/branches/{branchId:guid}/approval-queue")]
    [ProducesResponseType(typeof(List<ApprovalQueueItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<List<ApprovalQueueItemDto>>> GetQueue(Guid branchId, [FromQuery] Guid? tableId, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetApprovalQueueQuery(branchId, tableId), cancellationToken);
        return Ok(result);
    }

    /// <summary>Approves one item — assigns it to its station.</summary>
    [HttpPost("api/v1/order-items/{orderItemId:guid}/approve")]
    [ProducesResponseType(typeof(OrderItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<OrderItemDto>> Approve(Guid orderItemId, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new ApproveOrderItemCommand(orderItemId), cancellationToken);
        return Ok(result);
    }

    /// <summary>Rejects one item with a reason — never reaches a station or the bill.</summary>
    [HttpPost("api/v1/order-items/{orderItemId:guid}/reject")]
    [ProducesResponseType(typeof(OrderItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<OrderItemDto>> Reject(Guid orderItemId, [FromBody] RejectOrderItemRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new RejectOrderItemCommand(orderItemId, request.Reason), cancellationToken);
        return Ok(result);
    }

    /// <summary>Approves every pending item at a table in one action — still logs each item individually.</summary>
    [HttpPost("api/v1/tables/{tableId:guid}/approve-all")]
    [ProducesResponseType(typeof(List<OrderItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<OrderItemDto>>> ApproveAll(Guid tableId, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new ApproveAllForTableCommand(tableId), cancellationToken);
        return Ok(result);
    }

    /// <summary>Captain marks a Ready item Served once it's physically delivered to the table.</summary>
    [HttpPost("api/v1/order-items/{orderItemId:guid}/serve")]
    [ProducesResponseType(typeof(OrderItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<OrderItemDto>> MarkServed(Guid orderItemId, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new MarkOrderItemServedCommand(orderItemId), cancellationToken);
        return Ok(result);
    }

    /// <summary>Changes an item's quantity — only while it's still Pending or Approved.</summary>
    [HttpPost("api/v1/order-items/{orderItemId:guid}/quantity")]
    [ProducesResponseType(typeof(OrderItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<OrderItemDto>> ModifyQuantity(Guid orderItemId, [FromBody] ModifyOrderItemQuantityRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new ModifyOrderItemQuantityCommand(orderItemId, request.Quantity), cancellationToken);
        return Ok(result);
    }

    /// <summary>Cancels an item — Admin-only once it's Ready/Served, and a reason is required past Approved.</summary>
    [HttpPost("api/v1/order-items/{orderItemId:guid}/cancel")]
    [ProducesResponseType(typeof(OrderItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<OrderItemDto>> Cancel(Guid orderItemId, [FromBody] CancelOrderItemRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new CancelOrderItemCommand(orderItemId, request.Reason), cancellationToken);
        return Ok(result);
    }
}
