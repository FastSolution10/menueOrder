using MediatR;
using MenueOrder.Application.Features.AuditLog.DTOs;

namespace MenueOrder.Application.Features.AuditLog.Queries.GetAuditLog;

/// <summary>Filterable Audit Log Viewer — Owner/Admin only, most recent first, capped to a sane page size.</summary>
public record GetAuditLogQuery(
    Guid BranchId,
    DateTime? From,
    DateTime? To,
    string? Action,
    Guid? TableId) : IRequest<List<AuditLogEntryDto>>;
