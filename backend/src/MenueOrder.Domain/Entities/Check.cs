using MenueOrder.Domain.Common;

namespace MenueOrder.Domain.Entities;

/// <summary>The generated, locked bill for one TableSession — one Check per TableSession.</summary>
public class Check : BaseEntity
{
    public Guid TableSessionId { get; set; }
    public Guid BranchId { get; set; }
    public decimal Subtotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public string? DiscountLabel { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal ServiceChargeAmount { get; set; }
    public decimal GrandTotal { get; set; }
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;

    public TableSession TableSession { get; set; } = null!;
    public List<CheckCustomerBreakdown> CustomerBreakdowns { get; set; } = new();
}
