using MenueOrder.Domain.Common;
using MenueOrder.Domain.Enums;

namespace MenueOrder.Domain.Entities;

public class TableSession : BaseEntity
{
    public Guid TableId { get; set; }
    public Guid BranchId { get; set; }
    public TableSessionStatus Status { get; set; } = TableSessionStatus.Active;
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime LastActivityAt { get; set; } = DateTime.UtcNow;
    public DateTime? ClosedAt { get; set; }

    public Table Table { get; set; } = null!;
    public Branch Branch { get; set; } = null!;
    public List<CustomerSession> CustomerSessions { get; set; } = new();
}
