using MenueOrder.Domain.Common;
using MenueOrder.Domain.Enums;

namespace MenueOrder.Domain.Entities;

public class OrderItem : BaseEntity
{
    public Guid OrderId { get; set; }
    public Guid MenuItemId { get; set; }

    // Snapshotted at order time so later menu edits never rewrite history.
    public string ItemNameSnapshot { get; set; } = string.Empty;
    public decimal UnitPriceSnapshot { get; set; }
    public int Quantity { get; set; }

    public OrderItemStatus Status { get; set; } = OrderItemStatus.PendingApproval;
    public string? RejectionReason { get; set; }

    public Order Order { get; set; } = null!;
    public MenuItem MenuItem { get; set; } = null!;
    public List<OrderItemModifier> Modifiers { get; set; } = new();
}
