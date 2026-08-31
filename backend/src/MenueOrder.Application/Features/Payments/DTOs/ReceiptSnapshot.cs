using MenueOrder.Application.Features.TableAccounts.DTOs;

namespace MenueOrder.Application.Features.Payments.DTOs;

/// <summary>What gets serialized into Receipt.SnapshotJson — the frozen historical record.</summary>
public class ReceiptSnapshot
{
    public TableAccountDto Account { get; set; } = null!;
    public List<PaymentDto> Payments { get; set; } = new();
}
