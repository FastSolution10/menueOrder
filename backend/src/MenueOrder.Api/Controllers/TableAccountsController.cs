using MediatR;
using MenueOrder.Api.Contracts;
using MenueOrder.Application.Features.TableAccounts.DTOs;
using MenueOrder.Application.Features.TableAccounts.Commands.GenerateCheck;
using MenueOrder.Application.Features.TableAccounts.Queries.GetTableAccount;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MenueOrder.Api.Controllers;

/// <summary>The Table Account View — Owner/Admin/Captain (checked per-branch inside each handler).</summary>
[ApiController]
[Authorize(Policy = "AnyStaff")]
public class TableAccountsController : ControllerBase
{
    private readonly ISender _sender;

    public TableAccountsController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>Live preview before Generate Check, or the frozen check once one exists.</summary>
    [HttpGet("api/v1/table-sessions/{tableSessionId:guid}/account")]
    [ProducesResponseType(typeof(TableAccountDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TableAccountDto>> GetAccount(
        Guid tableSessionId,
        [FromQuery] decimal? discountAmount,
        [FromQuery] string? discountLabel,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetTableAccountQuery(tableSessionId, discountAmount, discountLabel), cancellationToken);
        return Ok(result);
    }

    /// <summary>Generates the check — moves the table session to Bill Requested and locks ordering.</summary>
    [HttpPost("api/v1/table-sessions/{tableSessionId:guid}/generate-check")]
    [ProducesResponseType(typeof(TableAccountDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TableAccountDto>> GenerateCheck(Guid tableSessionId, [FromBody] GenerateCheckRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GenerateCheckCommand(tableSessionId, request.DiscountAmount, request.DiscountLabel), cancellationToken);
        return Ok(result);
    }
}
