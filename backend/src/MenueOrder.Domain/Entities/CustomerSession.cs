using MenueOrder.Domain.Common;
using MenueOrder.Domain.Enums;

namespace MenueOrder.Domain.Entities;

public class CustomerSession : BaseEntity
{
    public Guid TableSessionId { get; set; }

    /// <summary>Sequential label within the table session — "A", "B", "C"...</summary>
    public string Label { get; set; } = string.Empty;

    public string SessionToken { get; set; } = string.Empty;

    /// <summary>True when a Captain created this on the customer's behalf (Manual Ordering fallback).</summary>
    public bool IsManual { get; set; }
    public Guid? CreatedByStaffUserId { get; set; }

    public DateTime LastActivityAt { get; set; } = DateTime.UtcNow;
    public CustomerSessionStatus Status { get; set; } = CustomerSessionStatus.Active;

    public TableSession TableSession { get; set; } = null!;
}
