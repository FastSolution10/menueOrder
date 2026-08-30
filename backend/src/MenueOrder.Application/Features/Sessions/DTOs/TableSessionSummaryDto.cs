namespace MenueOrder.Application.Features.Sessions.DTOs;

public class TableSessionSummaryDto
{
    public Guid Id { get; set; }
    public Guid TableId { get; set; }
    public int TableNumber { get; set; }
    public string Status { get; set; } = string.Empty;
    public int ActiveCustomerSessionCount { get; set; }
    public DateTime StartedAt { get; set; }
}
