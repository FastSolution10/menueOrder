using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Tickets.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Tickets.Queries.GetTicketsByStation;

public class GetTicketsByStationQueryHandler : IRequestHandler<GetTicketsByStationQuery, List<TicketDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUser _currentUser;

    public GetTicketsByStationQueryHandler(IApplicationDbContext context, ICurrentUser currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<List<TicketDto>> Handle(GetTicketsByStationQuery request, CancellationToken cancellationToken)
    {
        var station = await _context.Stations.AsNoTracking().FirstOrDefaultAsync(s => s.Id == request.StationId, cancellationToken)
            ?? throw new NotFoundException(nameof(Station), request.StationId);

        if (!_currentUser.HasRole(Role.Owner)
            && !_currentUser.HasRoleForBranch(Role.Admin, station.BranchId)
            && !_currentUser.HasRoleForBranch(Role.Captain, station.BranchId)
            && !_currentUser.Assignments.Any(a => a.Role == Role.Kitchen && a.StationIds.Contains(station.Id)))
        {
            throw new ForbiddenException("You can only view tickets for your assigned stations.");
        }

        // All three board columns (New/Preparing/Ready) stay visible until the Captain marks every
        // item Served — at that point the ticket has nothing left for Kitchen to track.
        var tickets = await _context.Tickets.AsNoTracking()
            .Include(t => t.Table)
            .Include(t => t.Items).ThenInclude(i => i.Modifiers)
            .Where(t => t.StationId == request.StationId && t.Items.Any(i => i.Status != OrderItemStatus.Served))
            .OrderBy(t => t.CreatedAt)
            .ToListAsync(cancellationToken);

        return tickets.Select(TicketResultMapper.ToTicketDto).ToList();
    }
}
