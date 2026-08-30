using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Orders.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Orders.Commands.CancelOrderItem;

public class CancelOrderItemCommandHandler : IRequestHandler<CancelOrderItemCommand, OrderItemDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUser _currentUser;

    public CancelOrderItemCommandHandler(IApplicationDbContext context, ICurrentUser currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<OrderItemDto> Handle(CancelOrderItemCommand request, CancellationToken cancellationToken)
    {
        var item = await _context.OrderItems
            .Include(oi => oi.Modifiers)
            .Include(oi => oi.Order).ThenInclude(o => o.TableSession)
            .FirstOrDefaultAsync(oi => oi.Id == request.OrderItemId, cancellationToken)
            ?? throw new NotFoundException(nameof(OrderItem), request.OrderItemId);

        if (item.Status is OrderItemStatus.Rejected or OrderItemStatus.Cancelled)
        {
            throw new ConflictException($"'{item.ItemNameSnapshot}' is already {item.Status}.");
        }

        var isOwnerOrAdmin = _currentUser.HasRole(Role.Owner) || _currentUser.HasRoleForBranch(Role.Admin, item.Order.BranchId);
        var isCaptain = _currentUser.HasRoleForBranch(Role.Captain, item.Order.BranchId);

        // Ready/Served already reached the table — cancelling them needs an Admin, not just a Captain.
        var needsAdmin = item.Status is OrderItemStatus.Ready or OrderItemStatus.Served;
        if (needsAdmin ? !isOwnerOrAdmin : !isOwnerOrAdmin && !isCaptain)
        {
            throw new ForbiddenException(needsAdmin
                ? "Only an Admin can cancel an item that's already Ready or Served."
                : "You can only cancel items for branches you manage.");
        }

        // Anything past Approved (i.e. prep already started) requires a stated reason.
        var reasonRequired = item.Status is not (OrderItemStatus.PendingApproval or OrderItemStatus.Approved);
        if (reasonRequired && string.IsNullOrWhiteSpace(request.Reason))
        {
            throw new ConflictException("A reason is required to cancel an item that's already being prepared or later.");
        }

        var previousStatus = item.Status;
        item.Status = OrderItemStatus.Cancelled;
        item.RejectionReason = request.Reason;
        item.TicketId = null;

        _context.AuditLogEntries.Add(new AuditLogEntry
        {
            BranchId = item.Order.BranchId,
            TableId = item.Order.TableSession.TableId,
            Action = "item_cancelled",
            ActorType = "Captain",
            ActorId = _currentUser.UserId,
            Success = true,
            Details = $"{item.ItemNameSnapshot} (was {previousStatus})" + (request.Reason is null ? string.Empty : $" — {request.Reason}"),
        });

        await _context.SaveChangesAsync(cancellationToken);

        return OrderResultMapper.ToOrderItemDto(item);
    }
}
