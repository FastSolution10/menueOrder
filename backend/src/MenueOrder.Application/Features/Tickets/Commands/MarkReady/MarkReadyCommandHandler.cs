using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Tickets.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Tickets.Commands.MarkReady;

public class MarkReadyCommandHandler : IRequestHandler<MarkReadyCommand, TicketDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUser _currentUser;
    private readonly IRealtimeNotifier _notifier;

    public MarkReadyCommandHandler(IApplicationDbContext context, ICurrentUser currentUser, IRealtimeNotifier notifier)
    {
        _context = context;
        _currentUser = currentUser;
        _notifier = notifier;
    }

    public async Task<TicketDto> Handle(MarkReadyCommand request, CancellationToken cancellationToken)
    {
        var ticket = await _context.Tickets
            .Include(t => t.Table)
            .Include(t => t.Items).ThenInclude(i => i.Modifiers)
            .FirstOrDefaultAsync(t => t.Id == request.TicketId, cancellationToken)
            ?? throw new NotFoundException(nameof(Ticket), request.TicketId);

        if (!_currentUser.HasRole(Role.Owner)
            && !_currentUser.HasRoleForBranch(Role.Admin, ticket.BranchId)
            && !_currentUser.Assignments.Any(a => a.Role == Role.Kitchen && a.StationIds.Contains(ticket.StationId)))
        {
            throw new ForbiddenException("You can only update tickets for your assigned stations.");
        }

        if (ticket.Status == TicketStatus.Ready)
        {
            throw new ConflictException("This ticket is already Ready.");
        }

        var now = DateTime.UtcNow;
        ticket.Status = TicketStatus.Ready;
        ticket.ReadyAt = now;
        foreach (var item in ticket.Items.Where(i => i.Status is OrderItemStatus.Approved or OrderItemStatus.Preparing))
        {
            item.Status = OrderItemStatus.Ready;
        }

        _context.AuditLogEntries.Add(new AuditLogEntry
        {
            BranchId = ticket.BranchId,
            TableId = ticket.TableId,
            Action = "ticket_ready",
            ActorType = "Kitchen",
            ActorId = _currentUser.UserId,
            Success = true,
        });

        await _context.SaveChangesAsync(cancellationToken);

        await _notifier.NotifyTableAsync(ticket.TableId, "TicketReady", new { ticket.Id }, cancellationToken);
        await _notifier.NotifyStationAsync(ticket.StationId, "TicketReady", new { ticket.Id }, cancellationToken);

        return TicketResultMapper.ToTicketDto(ticket);
    }
}
