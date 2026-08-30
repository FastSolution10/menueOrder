using MenueOrder.Domain.Common;
using MenueOrder.Domain.Enums;

namespace MenueOrder.Domain.Entities;

public class Table : BaseEntity
{
    public Guid BranchId { get; set; }
    public int TableNumber { get; set; }
    public TableStatus Status { get; set; } = TableStatus.Available;
    public string QrToken { get; set; } = string.Empty;
    public DateTime QrGeneratedAt { get; set; } = DateTime.UtcNow;

    public Branch Branch { get; set; } = null!;
}
