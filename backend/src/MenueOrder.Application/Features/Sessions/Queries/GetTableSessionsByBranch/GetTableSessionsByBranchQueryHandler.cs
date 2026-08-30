using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Sessions.DTOs;
using MenueOrder.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Sessions.Queries.GetTableSessionsByBranch;

public class GetTableSessionsByBranchQueryHandler : IRequestHandler<GetTableSessionsByBranchQuery, List<TableSessionSummaryDto>>
{
    private readonly IApplicationDbContext _context;

    public GetTableSessionsByBranchQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<TableSessionSummaryDto>> Handle(GetTableSessionsByBranchQuery request, CancellationToken cancellationToken)
    {
        var sessions = await _context.TableSessions
            .Include(ts => ts.Table)
            .Include(ts => ts.CustomerSessions)
            .Where(ts => ts.BranchId == request.BranchId && ts.Status != TableSessionStatus.Closed)
            .ToListAsync(cancellationToken);

        var now = DateTime.UtcNow;
        foreach (var session in sessions)
        {
            SessionExpiry.ExpireIfStale(session, now);
        }

        await _context.SaveChangesAsync(cancellationToken);

        return sessions
            .Where(ts => ts.Status != TableSessionStatus.Closed)
            .OrderBy(ts => ts.Table.TableNumber)
            .Select(ts => new TableSessionSummaryDto
            {
                Id = ts.Id,
                TableId = ts.TableId,
                TableNumber = ts.Table.TableNumber,
                Status = ts.Status.ToString(),
                ActiveCustomerSessionCount = ts.CustomerSessions.Count(cs => cs.Status == CustomerSessionStatus.Active),
                StartedAt = ts.StartedAt,
            })
            .ToList();
    }
}
