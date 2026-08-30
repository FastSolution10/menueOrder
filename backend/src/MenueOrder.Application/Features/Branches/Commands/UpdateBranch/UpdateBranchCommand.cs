using MediatR;
using MenueOrder.Application.Features.Branches.DTOs;

namespace MenueOrder.Application.Features.Branches.Commands.UpdateBranch;

public record UpdateBranchCommand(
    Guid Id,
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
    int RateLimitWindowMinutes) : IRequest<BranchDto>;
