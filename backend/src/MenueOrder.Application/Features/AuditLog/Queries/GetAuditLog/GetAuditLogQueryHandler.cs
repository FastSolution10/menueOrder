using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.AuditLog.DTOs;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.AuditLog.Queries.GetAuditLog;

public class GetAuditLogQueryHandler : IRequestHandler<GetAuditLogQuery, List<AuditLogEntryDto>>
{
    private const int MaxResults = 500;

    private readonly IApplicationDbContext _context;
    private readonly ICurrentUser _currentUser;

    public GetAuditLogQueryHandler(IApplicationDbContext context, ICurrentUser currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<List<AuditLogEntryDto>> Handle(GetAuditLogQuery request, CancellationToken cancellationToken)
    {
        if (!_currentUser.HasRole(Role.Owner) && !_currentUser.HasRoleForBranch(Role.Admin, request.BranchId))
        {
            throw new ForbiddenException("Only an Owner or Admin can review the audit log.");
        }

        var query = _context.AuditLogEntries.AsNoTracking()
            .Where(e => e.BranchId == request.BranchId);

        if (request.From.HasValue)
        {
            query = query.Where(e => e.OccurredAt >= request.From.Value);
        }
        if (request.To.HasValue)
        {
            query = query.Where(e => e.OccurredAt <= request.To.Value);
        }
        if (!string.IsNullOrWhiteSpace(request.Action))
        {
            query = query.Where(e => e.Action == request.Action);
        }
        if (request.TableId.HasValue)
        {
            query = query.Where(e => e.TableId == request.TableId.Value);
        }

        var entries = await query
            .OrderByDescending(e => e.OccurredAt)
            .Take(MaxResults)
            .ToListAsync(cancellationToken);

        var tableIds = entries.Where(e => e.TableId.HasValue).Select(e => e.TableId!.Value).Distinct().ToList();
        var tableNumbers = await _context.Tables.AsNoTracking()
            .Where(t => tableIds.Contains(t.Id))
            .ToDictionaryAsync(t => t.Id, t => t.TableNumber, cancellationToken);

        var staffActorIds = entries.Where(e => e.ActorType != "Client" && e.ActorType != "System" && e.ActorId.HasValue)
            .Select(e => e.ActorId!.Value).Distinct().ToList();
        var staffNames = await _context.StaffUsers.AsNoTracking()
            .Where(u => staffActorIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.Name, cancellationToken);

        return entries.Select(e => new AuditLogEntryDto
        {
            Id = e.Id,
            OccurredAt = e.OccurredAt,
            ActorType = e.ActorType,
            ActorName = e.ActorId.HasValue ? staffNames.GetValueOrDefault(e.ActorId.Value) : null,
            Action = e.Action,
            TableNumber = e.TableId.HasValue ? tableNumbers.GetValueOrDefault(e.TableId.Value) : null,
            Details = e.Details,
            Success = e.Success,
        }).ToList();
    }
}
