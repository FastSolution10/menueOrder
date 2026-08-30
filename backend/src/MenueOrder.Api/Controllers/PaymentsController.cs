using MediatR;
using MenueOrder.Api.Contracts;
using MenueOrder.Application.Features.Payments.DTOs;
using MenueOrder.Application.Features.Payments.Commands.AddPayment;
using MenueOrder.Application.Features.Payments.Commands.CloseTableSession;
using MenueOrder.Application.Features.Payments.Commands.ConfirmPayment;
using MenueOrder.Application.Features.Payments.Queries.GetPaymentsByTableSession;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MenueOrder.Api.Controllers;

/// <summary>Payment Collection and session closing. Every action is authorized per-branch inside its handler.</summary>
[ApiController]
[Authorize(Policy = "AnyStaff")]
public class PaymentsController : ControllerBase
{
    private readonly ISender _sender;

    public PaymentsController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>The Table Account total, payments recorded so far, and the remaining balance.</summary>
    [HttpGet("api/v1/table-sessions/{tableSessionId:guid}/payments")]
    [ProducesResponseType(typeof(PaymentSummaryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PaymentSummaryDto>> GetPayments(Guid tableSessionId, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetPaymentsByTableSessionQuery(tableSessionId), cancellationToken);
        return Ok(result);
    }

    /// <summary>Records a payment — combined for the table, or scoped to one customer session.</summary>
    [HttpPost("api/v1/table-sessions/{tableSessionId:guid}/payments")]
    [ProducesResponseType(typeof(PaymentSummaryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PaymentSummaryDto>> AddPayment(Guid tableSessionId, [FromBody] AddPaymentRequest request, CancellationToken cancellationToken)
    {
        var command = new AddPaymentCommand(tableSessionId, request.Amount, request.Method, request.Reference, request.CustomerSessionId);
        var result = await _sender.Send(command, cancellationToken);
        return Ok(result);
    }

    /// <summary>Confirms a customer-initiated "I've Paid" claim.</summary>
    [HttpPost("api/v1/payments/{paymentId:guid}/confirm")]
    [ProducesResponseType(typeof(PaymentSummaryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PaymentSummaryDto>> ConfirmPayment(Guid paymentId, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new ConfirmPaymentCommand(paymentId), cancellationToken);
        return Ok(result);
    }

    /// <summary>"Confirm &amp; Close Table" — only succeeds once Remaining is 0. Writes the receipt snapshot and frees the table.</summary>
    [HttpPost("api/v1/table-sessions/{tableSessionId:guid}/close")]
    [ProducesResponseType(typeof(ReceiptDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ReceiptDto>> Close(Guid tableSessionId, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new CloseTableSessionCommand(tableSessionId), cancellationToken);
        return Ok(result);
    }
}
