using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Orders.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Approvals.Commands.RejectOrderItem;

public class RejectOrderItemCommandHandler : IRequestHandler<RejectOrderItemCommand, OrderItemDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUser _currentUser;
    private readonly IRealtimeNotifier _notifier;

    public RejectOrderItemCommandHandler(IApplicationDbContext context, ICurrentUser currentUser, IRealtimeNotifier notifier)
    {
        _context = context;
        _currentUser = currentUser;
        _notifier = notifier;
    }

    public async Task<OrderItemDto> Handle(RejectOrderItemCommand request, CancellationToken cancellationToken)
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
            throw new ForbiddenException("You can only reject items for branches you manage.");
        }

        OrderApprovalHelper.Reject(_context, item, request.Reason, _currentUser.UserId);
        await _context.SaveChangesAsync(cancellationToken);

        await _notifier.NotifyTableAsync(item.Order.TableSession.TableId, "ItemRejected", new { OrderItemId = item.Id, request.Reason }, cancellationToken);

        return OrderResultMapper.ToOrderItemDto(item);
    }
}
