using MenueOrder.Domain.Enums;

namespace MenueOrder.Api.Contracts;

/// <summary>Payload for the Captain "Add Payment" form.</summary>
public record AddPaymentRequest(decimal Amount, PaymentMethod Method, string? Reference, Guid? CustomerSessionId);

/// <summary>Payload for the customer's "I've Paid" button — Amount is always computed server-side from their check breakdown.</summary>
public record RequestCustomerPaymentRequest(PaymentMethod Method);
