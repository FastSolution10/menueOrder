namespace MenueOrder.Api.Contracts;

/// <summary>Payload for creating or updating a restaurant.</summary>
public record RestaurantRequest(string Name, string? LegalName, string? LogoUrl, string DefaultCurrency);
