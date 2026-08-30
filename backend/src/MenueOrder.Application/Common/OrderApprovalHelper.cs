using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;

namespace MenueOrder.Application.Common;

/// <summary>Shared per-item approve/reject logic — approval is always per item, never per whole order.</summary>
public static class OrderApprovalHelper
{
    /// <summary>Requires <paramref name="item"/>.MenuItem and .Order.TableSession to be loaded.</summary>
    public static void Approve(IApplicationDbContext context, OrderItem item, Guid? actorId)
    {
        if (item.Status != OrderItemStatus.PendingApproval)
        {
            throw new ConflictException($"'{item.ItemNameSnapshot}' is no longer pending approval.");
        }

        item.Status = OrderItemStatus.Approved;
        item.StationId = item.MenuItem.StationId;

        context.AuditLogEntries.Add(new AuditLogEntry
        {
            BranchId = item.Order.BranchId,
            TableId = item.Order.TableSession.TableId,
            Action = "item_approved",
            ActorType = "Captain",
            ActorId = actorId,
            Success = true,
            Details = $"{item.Quantity}x {item.ItemNameSnapshot}",
        });
    }

    public static void Reject(IApplicationDbContext context, OrderItem item, string reason, Guid? actorId)
    {
        if (item.Status != OrderItemStatus.PendingApproval)
        {
            throw new ConflictException($"'{item.ItemNameSnapshot}' is no longer pending approval.");
        }

        item.Status = OrderItemStatus.Rejected;
        item.RejectionReason = reason;

        context.AuditLogEntries.Add(new AuditLogEntry
        {
            BranchId = item.Order.BranchId,
            TableId = item.Order.TableSession.TableId,
            Action = "item_rejected",
            ActorType = "Captain",
            ActorId = actorId,
            Success = true,
            Details = $"{item.Quantity}x {item.ItemNameSnapshot} — {reason}",
        });
    }
}
