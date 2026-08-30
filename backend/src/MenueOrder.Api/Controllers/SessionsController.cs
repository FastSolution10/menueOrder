using MediatR;
using MenueOrder.Api.Contracts;
using MenueOrder.Application.Features.Orders.DTOs;
using MenueOrder.Application.Features.Orders.Queries.GetMyOrders;
using MenueOrder.Application.Features.Payments.DTOs;
using MenueOrder.Application.Features.Payments.Commands.RequestCustomerPayment;
using MenueOrder.Application.Features.TableAccounts.DTOs;
using MenueOrder.Application.Features.TableAccounts.Queries.GetMyCheck;
using MenueOrder.Application.Features.Sessions.DTOs;
using MenueOrder.Application.Features.Sessions.Commands.ScanTable;
using MenueOrder.Application.Features.Sessions.Queries.GetCustomerSession;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MenueOrder.Api.Controllers;

/// <summary>Customer-facing session endpoints. No login — Clients are identified only by their opaque session token.</summary>
[ApiController]
[Route("api/v1")]
[AllowAnonymous]
public class SessionsController : ControllerBase
{
    private readonly ISender _sender;

    public SessionsController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>Resolves a scanned QR token into a Table Session + Customer Session, after the geofence check.</summary>
    [HttpPost("scan")]
    [ProducesResponseType(typeof(ScanResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ScanResultDto>> Scan([FromBody] ScanRequest request, CancellationToken cancellationToken)
    {
        var command = new ScanTableCommand(request.QrToken, request.Latitude, request.Longitude, request.ExistingCustomerSessionToken);
        var result = await _sender.Send(command, cancellationToken);
        return Ok(result);
    }

    /// <summary>Resumes a browser's stored customer session on page reload.</summary>
    [HttpGet("customer-sessions/{token}")]
    [ProducesResponseType(typeof(ScanResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ScanResultDto>> GetCustomerSession(string token, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetCustomerSessionQuery(token), cancellationToken);
        return Ok(result);
    }

    /// <summary>The "My Orders" list — every order this customer session has submitted, newest first.</summary>
    [HttpGet("customer-sessions/{token}/orders")]
    [ProducesResponseType(typeof(List<OrderDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<OrderDto>>> GetMyOrders(string token, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetMyOrdersQuery(token), cancellationToken);
        return Ok(result);
    }

    /// <summary>Customer Check View — their own breakdown plus the shared table grand total.</summary>
    [HttpGet("customer-sessions/{token}/check")]
    [ProducesResponseType(typeof(MyCheckDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<MyCheckDto>> GetMyCheck(string token, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetMyCheckQuery(token), cancellationToken);
        return Ok(result);
    }

    /// <summary>Customer's "I've Paid" — flags their sub-bill amount for staff manual confirmation.</summary>
    [HttpPost("customer-sessions/{token}/pay")]
    [ProducesResponseType(typeof(PaymentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PaymentDto>> RequestPayment(string token, [FromBody] RequestCustomerPaymentRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new RequestCustomerPaymentCommand(token, request.Method), cancellationToken);
        return Ok(result);
    }
}
