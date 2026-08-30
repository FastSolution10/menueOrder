using MediatR;
using MenueOrder.Api.Contracts;
using MenueOrder.Application.Features.Tables.DTOs;
using MenueOrder.Application.Features.Tables.Commands.CreateTable;
using MenueOrder.Application.Features.Tables.Commands.DeleteTable;
using MenueOrder.Application.Features.Tables.Commands.GenerateTables;
using MenueOrder.Application.Features.Tables.Commands.RegenerateTableQr;
using MenueOrder.Application.Features.Tables.Commands.SetTableStatus;
using MenueOrder.Application.Features.Tables.Queries.GetTablesByBranch;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MenueOrder.Api.Controllers;

/// <summary>Table &amp; QR management for a branch — Owner/Admin only.</summary>
[ApiController]
[Route("api/v1/branches/{branchId:guid}/tables")]
[Authorize(Policy = "OwnerOrAdmin")]
public class TablesController : ControllerBase
{
    private readonly ISender _sender;

    public TablesController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>Lists the tables for a branch, ordered by table number.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<TableDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<TableDto>>> GetByBranch(Guid branchId, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetTablesByBranchQuery(branchId), cancellationToken);
        return Ok(result);
    }

    /// <summary>Bulk-creates a run of tables, continuing from the highest existing number by default.</summary>
    [HttpPost("generate")]
    [ProducesResponseType(typeof(List<TableDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<List<TableDto>>> Generate(Guid branchId, [FromBody] GenerateTablesRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GenerateTablesCommand(branchId, request.Count, request.StartingNumber), cancellationToken);
        return Ok(result);
    }

    /// <summary>Creates a single table, e.g. to fill a gap left by a deleted one.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(TableDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TableDto>> Create(Guid branchId, [FromBody] CreateTableRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new CreateTableCommand(branchId, request.TableNumber), cancellationToken);
        return CreatedAtAction(nameof(GetByBranch), new { branchId }, result);
    }

    /// <summary>Invalidates the table's current QR token and issues a new one.</summary>
    [HttpPost("{id:guid}/regenerate-qr")]
    [ProducesResponseType(typeof(TableDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TableDto>> RegenerateQr(Guid branchId, Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new RegenerateTableQrCommand(id), cancellationToken);
        return Ok(result);
    }

    /// <summary>Manually sets a table to Available, Maintenance, or Closed.</summary>
    [HttpPatch("{id:guid}/status")]
    [ProducesResponseType(typeof(TableDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TableDto>> SetStatus(Guid branchId, Guid id, [FromBody] TableStatusRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new SetTableStatusCommand(id, request.Status), cancellationToken);
        return Ok(result);
    }

    /// <summary>Deletes a table — blocked once it has any session history.</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(Guid branchId, Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteTableCommand(id), cancellationToken);
        return NoContent();
    }
}
