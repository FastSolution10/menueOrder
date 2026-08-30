using MediatR;
using MenueOrder.Api.Contracts;
using MenueOrder.Application.Features.Orders.DTOs;
using MenueOrder.Application.Features.Orders.Commands.SubmitOrder;
using MenueOrder.Application.Features.Orders.Queries.GetBranchMenu;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MenueOrder.Api.Controllers;

/// <summary>Customer-facing menu browsing and order submission. No login — identity is the session token.</summary>
[ApiController]
[Route("api/v1")]
[AllowAnonymous]
public class OrdersController : ControllerBase
{
    private readonly ISender _sender;

    public OrdersController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>The Available-only menu a customer browses, grouped by category.</summary>
    [HttpGet("branches/{branchId:guid}/public-menu")]
    [ProducesResponseType(typeof(BranchMenuDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BranchMenuDto>> GetPublicMenu(Guid branchId, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetBranchMenuQuery(branchId), cancellationToken);
        return Ok(result);
    }

    /// <summary>Submits the customer's cart as a new Order, Pending Captain Approval.</summary>
    [HttpPost("orders")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<OrderDto>> Submit([FromBody] SubmitOrderRequest request, CancellationToken cancellationToken)
    {
        var command = new SubmitOrderCommand(request.CustomerSessionToken, request.Lines, request.Latitude, request.Longitude);
        var result = await _sender.Send(command, cancellationToken);
        return Ok(result);
    }
}
