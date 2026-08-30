namespace MenueOrder.Api.Contracts;

/// <summary>Payload for rejecting a single item — Reason must be one of the short pick-list values.</summary>
public record RejectOrderItemRequest(string Reason);
