using MenueOrder.Domain.Common;
using MenueOrder.Domain.Enums;

namespace MenueOrder.Domain.Entities;

public class Payment : BaseEntity
{
    public Guid TableSessionId { get; set; }
    public Guid CheckId { get; set; }

    /// <summary>Null for a single combined payment covering the whole table.</summary>
    public Guid? CustomerSessionId { get; set; }

    public decimal Amount { get; set; }
    public PaymentMethod Method { get; set; }
    public string? Reference { get; set; }

    /// <summary>Staff-recorded payments are confirmed immediately; a customer's "I've Paid" starts unconfirmed.</summary>
    public bool IsConfirmed { get; set; } = true;

    public Guid? RecordedByStaffUserId { get; set; }
    public DateTime RecordedAt { get; set; } = DateTime.UtcNow;

    public TableSession TableSession { get; set; } = null!;
    public Check Check { get; set; } = null!;
    public CustomerSession? CustomerSession { get; set; }
}
