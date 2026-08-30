namespace MenueOrder.Api.Contracts;

/// <summary>Payload sent right after a QR scan — coordinates come from the browser's Geolocation API.</summary>
public record ScanRequest(string QrToken, decimal? Latitude, decimal? Longitude, string? ExistingCustomerSessionToken);
