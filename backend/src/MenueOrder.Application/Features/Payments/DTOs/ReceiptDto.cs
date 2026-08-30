namespace MenueOrder.Application.Features.Payments.DTOs;

public class ReceiptDto
{
    public Guid Id { get; set; }
    public Guid TableSessionId { get; set; }
    public int TableNumber { get; set; }
    public decimal GrandTotal { get; set; }
    public DateTime ClosedAt { get; set; }
}
