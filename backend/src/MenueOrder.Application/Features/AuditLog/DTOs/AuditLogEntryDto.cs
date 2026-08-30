namespace MenueOrder.Application.Features.AuditLog.DTOs;

public class AuditLogEntryDto
{
    public Guid Id { get; set; }
    public DateTime OccurredAt { get; set; }
    public string ActorType { get; set; } = string.Empty;
    public string? ActorName { get; set; }
    public string Action { get; set; } = string.Empty;
    public int? TableNumber { get; set; }
    public string? Details { get; set; }
    public bool Success { get; set; }
}
