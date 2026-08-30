using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Sessions.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Sessions.Queries.GetTableSessionById;

public class GetTableSessionByIdQueryHandler : IRequestHandler<GetTableSessionByIdQuery, TableSessionDetailDto>
{
    private readonly IApplicationDbContext _context;

    public GetTableSessionByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<TableSessionDetailDto> Handle(GetTableSessionByIdQuery request, CancellationToken cancellationToken)
    {
        var session = await _context.TableSessions
            .Include(ts => ts.Table)
            .Include(ts => ts.CustomerSessions)
            .FirstOrDefaultAsync(ts => ts.Id == request.TableSessionId, cancellationToken)
            ?? throw new NotFoundException(nameof(TableSession), request.TableSessionId);

        SessionExpiry.ExpireIfStale(session, DateTime.UtcNow);
        await _context.SaveChangesAsync(cancellationToken);

        return new TableSessionDetailDto
        {
            Id = session.Id,
            TableId = session.TableId,
            TableNumber = session.Table.TableNumber,
            Status = session.Status.ToString(),
            StartedAt = session.StartedAt,
            CustomerSessions = session.CustomerSessions
                .OrderBy(cs => cs.Label)
                .Select(cs => new CustomerSessionInfoDto
                {
                    Id = cs.Id,
                    Label = cs.Label,
                    IsManual = cs.IsManual,
                    Status = cs.Status.ToString(),
                    LastActivityAt = cs.LastActivityAt,
                })
                .ToList(),
        };
    }
}
