using MenueOrder.Domain.Common;

namespace MenueOrder.Domain.Entities;

public class Modifier : BaseEntity
{
    public Guid ModifierGroupId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal PriceAdjustment { get; set; }
    public bool IsAvailable { get; set; } = true;

    public ModifierGroup ModifierGroup { get; set; } = null!;
}
