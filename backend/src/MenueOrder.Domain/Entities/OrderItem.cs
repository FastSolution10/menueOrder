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

    /// <summary>Doubles as the cancellation reason once Status is Cancelled — same "why this item didn't make it" concept.</summary>
    public string? RejectionReason { get; set; }

    /// <summary>Snapshotted from Item.Station at approval time — the station this ticket routes to.</summary>
    public Guid? StationId { get; set; }
    public Guid? TicketId { get; set; }

    public Order Order { get; set; } = null!;
    public MenuItem MenuItem { get; set; } = null!;
    public Station? Station { get; set; }
    public Ticket? Ticket { get; set; }
    public List<OrderItemModifier> Modifiers { get; set; } = new();
}
