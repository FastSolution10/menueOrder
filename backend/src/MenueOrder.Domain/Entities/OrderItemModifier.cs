using MenueOrder.Domain.Common;

namespace MenueOrder.Domain.Entities;

public class OrderItemModifier : BaseEntity
{
    public Guid OrderItemId { get; set; }

    /// <summary>Null once the source Modifier row is deleted — the snapshot below is what history relies on.</summary>
    public Guid? ModifierId { get; set; }
    public string NameSnapshot { get; set; } = string.Empty;
    public decimal PriceAdjustmentSnapshot { get; set; }

    public OrderItem OrderItem { get; set; } = null!;
}
