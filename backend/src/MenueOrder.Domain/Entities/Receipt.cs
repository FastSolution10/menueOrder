using MenueOrder.Domain.Common;

namespace MenueOrder.Domain.Entities;

/// <summary>Immutable snapshot written once a table session closes — the historical "receipt" for reporting/audit.</summary>
public class Receipt : BaseEntity
{
    public Guid TableSessionId { get; set; }
    public Guid CheckId { get; set; }
    public Guid BranchId { get; set; }
    public int TableNumber { get; set; }
    public decimal GrandTotal { get; set; }

    /// <summary>Serialized TableAccountDto + payments at close time — the frozen record.</summary>
    public string SnapshotJson { get; set; } = string.Empty;

    public DateTime ClosedAt { get; set; } = DateTime.UtcNow;

    public TableSession TableSession { get; set; } = null!;
}
