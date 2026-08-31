using MenueOrder.Application.Features.TableAccounts.DTOs;

namespace MenueOrder.Application.Features.Payments.DTOs;

/// <summary>The frozen snapshot for one closed table — Table History drill-in.</summary>
public class ReceiptDetailDto
{
    public Guid Id { get; set; }
    public int TableNumber { get; set; }
    public decimal GrandTotal { get; set; }
    public DateTime ClosedAt { get; set; }
    public TableAccountDto Account { get; set; } = null!;
    public List<PaymentDto> Payments { get; set; } = new();
}
