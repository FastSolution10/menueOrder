using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Orders.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Approvals.Commands.ApproveOrderItem;

public class ApproveOrderItemCommandHandler : IRequestHandler<ApproveOrderItemCommand, OrderItemDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUser _currentUser;
    private readonly IRealtimeNotifier _notifier;

    public ApproveOrderItemCommandHandler(IApplicationDbContext context, ICurrentUser currentUser, IRealtimeNotifier notifier)
    {
        _context = context;
        _currentUser = currentUser;
        _notifier = notifier;
    }

    public async Task<OrderItemDto> Handle(ApproveOrderItemCommand request, CancellationToken cancellationToken)
    {
        var item = await _context.OrderItems
            .Include(oi => oi.MenuItem)
            .Include(oi => oi.Modifiers)
            .Include(oi => oi.Order).ThenInclude(o => o.TableSession)
            .FirstOrDefaultAsync(oi => oi.Id == request.OrderItemId, cancellationToken)
            ?? throw new NotFoundException(nameof(OrderItem), request.OrderItemId);

        if (!_currentUser.HasRole(Role.Owner)
            && !_currentUser.HasRoleForBranch(Role.Admin, item.Order.BranchId)
            && !_currentUser.HasRoleForBranch(Role.Captain, item.Order.BranchId))
        {
            throw new ForbiddenException("You can only approve items for branches you manage.");
        }

        OrderApprovalHelper.Approve(_context, item, _currentUser.UserId);
        TicketBuilder.CreateTicketsForBatch(_context, [item], item.Order.BranchId, item.Order.TableSession.TableId);
        await _context.SaveChangesAsync(cancellationToken);

        await _notifier.NotifyTableAsync(item.Order.TableSession.TableId, "ItemApproved", new { OrderItemId = item.Id }, cancellationToken);
        if (item.StationId.HasValue)
        {
            await _notifier.NotifyStationAsync(item.StationId.Value, "TicketCreated", new { item.TicketId }, cancellationToken);
        }

        // Re-load the Station nav for the response now that StationId has been set.
        if (item.StationId.HasValue)
        {
            item.Station = await _context.Stations.AsNoTracking().FirstOrDefaultAsync(s => s.Id == item.StationId, cancellationToken);
        }

        return OrderResultMapper.ToOrderItemDto(item);
    }
}
