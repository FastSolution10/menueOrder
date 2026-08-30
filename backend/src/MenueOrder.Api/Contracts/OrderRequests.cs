using MenueOrder.Application.Features.Orders.Commands;

namespace MenueOrder.Api.Contracts;

/// <summary>Payload for the customer-facing "Submit Order".</summary>
public record SubmitOrderRequest(string CustomerSessionToken, List<CartLineInput> Lines);

/// <summary>Payload for Captain Manual Ordering on a customer's behalf.</summary>
public record SubmitManualOrderRequest(List<CartLineInput> Lines);
