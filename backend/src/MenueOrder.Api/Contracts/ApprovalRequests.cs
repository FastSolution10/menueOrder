namespace MenueOrder.Api.Contracts;

/// <summary>Payload for rejecting a single item — Reason must be one of the short pick-list values.</summary>
public record RejectOrderItemRequest(string Reason);

/// <summary>Payload for the "Modify Quantity" action.</summary>
public record ModifyOrderItemQuantityRequest(int Quantity);

/// <summary>Payload for the "Cancel Item" action — Reason is required once the item is past Approved.</summary>
public record CancelOrderItemRequest(string? Reason);
