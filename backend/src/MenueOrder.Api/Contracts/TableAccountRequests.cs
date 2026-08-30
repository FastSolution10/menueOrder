namespace MenueOrder.Api.Contracts;

/// <summary>Payload for the "Generate Check" action.</summary>
public record GenerateCheckRequest(decimal DiscountAmount, string? DiscountLabel);
