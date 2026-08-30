using MenueOrder.Application.Features.Payments.DTOs;
using MenueOrder.Domain.Entities;

namespace MenueOrder.Application.Common;

public static class PaymentResultMapper
{
    public static PaymentDto ToPaymentDto(Payment payment) => new()
    {
        Id = payment.Id,
        Amount = payment.Amount,
        Method = payment.Method.ToString(),
        Reference = payment.Reference,
        IsConfirmed = payment.IsConfirmed,
        CustomerSessionId = payment.CustomerSessionId,
        CustomerSessionLabel = payment.CustomerSession?.Label,
        RecordedAt = payment.RecordedAt,
    };

    public static PaymentSummaryDto ToSummaryDto(Guid tableSessionId, decimal grandTotal, IReadOnlyCollection<Payment> payments)
    {
        var totalConfirmed = payments.Where(p => p.IsConfirmed).Sum(p => p.Amount);
        var remaining = Math.Max(0, grandTotal - totalConfirmed);
        return new PaymentSummaryDto
        {
            TableSessionId = tableSessionId,
            GrandTotal = grandTotal,
            TotalConfirmedPaid = totalConfirmed,
            Remaining = remaining,
            CanClose = remaining == 0,
            Payments = payments.OrderBy(p => p.RecordedAt).Select(ToPaymentDto).ToList(),
        };
    }
}
