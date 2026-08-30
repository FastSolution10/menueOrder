using MenueOrder.Application.Features.Orders.Commands;

namespace MenueOrder.Api.Contracts;

/// <summary>Payload for the customer-facing "Submit Order" — Latitude/Longitude re-run the geofence check.</summary>
public record SubmitOrderRequest(string CustomerSessionToken, List<CartLineInput> Lines, decimal? Latitude, decimal? Longitude);

/// <summary>Payload for Captain Manual Ordering on a customer's behalf.</summary>
public record SubmitManualOrderRequest(List<CartLineInput> Lines);
