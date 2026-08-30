using MenueOrder.Domain.Common;

namespace MenueOrder.Domain.Entities;

// TODO(Feature 12): grow into the full filterable Audit Log Viewer (approvals, payments, QR regeneration, etc.).
public class AuditLogEntry : BaseEntity
{
    public Guid? BranchId { get; set; }
    public Guid? TableId { get; set; }
    public string Action { get; set; } = string.Empty;

    /// <summary>"Client" | "Captain" | "System".</summary>
    public string ActorType { get; set; } = string.Empty;
    public Guid? ActorId { get; set; }
    public bool Success { get; set; }
    public string? Details { get; set; }
    public DateTime OccurredAt { get; set; } = DateTime.UtcNow;
}
