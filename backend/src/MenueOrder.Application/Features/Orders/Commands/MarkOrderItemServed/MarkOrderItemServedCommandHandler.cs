using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Orders.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Orders.Commands.MarkOrderItemServed;

public class MarkOrderItemServedCommandHandler : IRequestHandler<MarkOrderItemServedCommand, OrderItemDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUser _currentUser;

    public MarkOrderItemServedCommandHandler(IApplicationDbContext context, ICurrentUser currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<OrderItemDto> Handle(MarkOrderItemServedCommand request, CancellationToken cancellationToken)
    {
        var item = await _context.OrderItems
            .Include(oi => oi.Modifiers)
            .Include(oi => oi.Order).ThenInclude(o => o.TableSession)
            .FirstOrDefaultAsync(oi => oi.Id == request.OrderItemId, cancellationToken)
            ?? throw new NotFoundException(nameof(OrderItem), request.OrderItemId);

        if (!_currentUser.HasRole(Role.Owner)
            && !_currentUser.HasRoleForBranch(Role.Admin, item.Order.BranchId)
            && !_currentUser.HasRoleForBranch(Role.Captain, item.Order.BranchId))
        {
            throw new ForbiddenException("You can only update items for branches you manage.");
        }

        if (item.Status != OrderItemStatus.Ready)
        {
            throw new ConflictException($"'{item.ItemNameSnapshot}' isn't Ready yet.");
        }

        item.Status = OrderItemStatus.Served;

        _context.AuditLogEntries.Add(new AuditLogEntry
        {
            BranchId = item.Order.BranchId,
            TableId = item.Order.TableSession.TableId,
            Action = "item_served",
            ActorType = "Captain",
            ActorId = _currentUser.UserId,
            Success = true,
            Details = $"{item.Quantity}x {item.ItemNameSnapshot}",
        });

        await _context.SaveChangesAsync(cancellationToken);

        return OrderResultMapper.ToOrderItemDto(item);
    }
}
