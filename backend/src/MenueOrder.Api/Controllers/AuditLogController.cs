using MediatR;
using MenueOrder.Application.Features.AuditLog.DTOs;
using MenueOrder.Application.Features.AuditLog.Queries.GetAuditLog;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MenueOrder.Api.Controllers;

/// <summary>The filterable Audit Log Viewer — Owner/Admin only (checked inside the handler).</summary>
[ApiController]
[Authorize(Policy = "OwnerOrAdmin")]
public class AuditLogController : ControllerBase
{
    private readonly ISender _sender;

    public AuditLogController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>Filterable audit log for a branch — timestamp, actor, action, table, details.</summary>
    [HttpGet("api/v1/branches/{branchId:guid}/audit-log")]
    [ProducesResponseType(typeof(List<AuditLogEntryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<List<AuditLogEntryDto>>> GetLog(
        Guid branchId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] string? action,
        [FromQuery] Guid? tableId,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetAuditLogQuery(branchId, from, to, action, tableId), cancellationToken);
        return Ok(result);
    }
}
