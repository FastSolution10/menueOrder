using MenueOrder.Application.Features.Branches.DTOs;

namespace MenueOrder.Api.Contracts;

/// <summary>Payload for creating or updating a branch.</summary>
public record BranchRequest(
    string Name,
    string Address,
    string City,
    decimal? Latitude,
    decimal? Longitude,
    int GeofenceRadiusMeters,
    decimal TaxRatePercent,
    decimal ServiceChargePercent,
    string? CurrencyOverride,
    List<OpeningHourDto>? OpeningHours,
    int MaxOrdersPerCustomerSessionPerWindow,
    int RateLimitWindowMinutes);

/// <summary>Payload for changing a branch's active/inactive status.</summary>
public record BranchStatusRequest(string Status);
