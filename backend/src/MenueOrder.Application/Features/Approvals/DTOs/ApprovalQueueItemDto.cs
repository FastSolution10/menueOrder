namespace MenueOrder.Application.Features.Approvals.DTOs;

public class ApprovalQueueItemDto
{
    public Guid OrderItemId { get; set; }
    public Guid OrderId { get; set; }
    public Guid CustomerSessionId { get; set; }
    public string CustomerSessionLabel { get; set; } = string.Empty;
    public Guid TableId { get; set; }
    public int TableNumber { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public List<string> ModifierNames { get; set; } = new();
    public DateTime SubmittedAt { get; set; }
}
