namespace MenueOrder.Application.Features.Payments.DTOs;

public class PaymentDto
{
    public Guid Id { get; set; }
    public decimal Amount { get; set; }
    public string Method { get; set; } = string.Empty;
    public string? Reference { get; set; }
    public bool IsConfirmed { get; set; }
    public Guid? CustomerSessionId { get; set; }
    public string? CustomerSessionLabel { get; set; }
    public DateTime RecordedAt { get; set; }
}

public class PaymentSummaryDto
{
    public Guid TableSessionId { get; set; }
    public decimal GrandTotal { get; set; }
    public decimal TotalConfirmedPaid { get; set; }
    public decimal Remaining { get; set; }
    public bool CanClose { get; set; }
    public List<PaymentDto> Payments { get; set; } = new();
}
