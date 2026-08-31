using MediatR;
using MenueOrder.Application.Features.Payments.DTOs;
using MenueOrder.Application.Features.Payments.Queries.GetReceiptDetail;
using MenueOrder.Application.Features.Payments.Queries.GetReceiptsByBranch;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MenueOrder.Api.Controllers;

/// <summary>Table History — the closed-table receipts a branch has accumulated. Owner/Admin/Captain.</summary>
[ApiController]
[Authorize(Policy = "AnyStaff")]
public class ReceiptsController : ControllerBase
{
    private readonly ISender _sender;

    public ReceiptsController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>Lists receipts for a branch, newest first — pass date (yyyy-MM-dd) to scope to one day.</summary>
    [HttpGet("api/v1/branches/{branchId:guid}/receipts")]
    [ProducesResponseType(typeof(List<ReceiptDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<List<ReceiptDto>>> GetByBranch(Guid branchId, [FromQuery] DateOnly? date, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetReceiptsByBranchQuery(branchId, date), cancellationToken);
        return Ok(result);
    }

    /// <summary>The frozen breakdown + payments for one closed table.</summary>
    [HttpGet("api/v1/receipts/{id:guid}")]
    [ProducesResponseType(typeof(ReceiptDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReceiptDetailDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetReceiptDetailQuery(id), cancellationToken);
        return Ok(result);
    }
}
