using MenueOrder.Domain.Common;

namespace MenueOrder.Domain.Entities;

/// <summary>One customer session's proportional slice of a Check — the split-bill sub-total.</summary>
public class CheckCustomerBreakdown : BaseEntity
{
    public Guid CheckId { get; set; }
    public Guid CustomerSessionId { get; set; }
    public string CustomerSessionLabel { get; set; } = string.Empty;
    public decimal Subtotal { get; set; }
    public decimal DiscountShare { get; set; }
    public decimal TaxShare { get; set; }
    public decimal ServiceChargeShare { get; set; }
    public decimal Total { get; set; }

    public Check Check { get; set; } = null!;
}
