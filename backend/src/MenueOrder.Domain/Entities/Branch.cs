using MenueOrder.Domain.Common;
using MenueOrder.Domain.Enums;

namespace MenueOrder.Domain.Entities;

public class Branch : BaseEntity
{
    public Guid RestaurantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public BranchStatus Status { get; set; } = BranchStatus.Active;
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public int GeofenceRadiusMeters { get; set; }
    public decimal TaxRatePercent { get; set; }
    public decimal ServiceChargePercent { get; set; }
    public string? CurrencyOverride { get; set; }
    public List<OpeningHour> OpeningHours { get; set; } = new();

    /// <summary>Order-submission rate limit — blunts spam/scripted abuse of a shared QR link.</summary>
    public int MaxOrdersPerCustomerSessionPerWindow { get; set; } = 10;
    public int RateLimitWindowMinutes { get; set; } = 15;

    public Restaurant Restaurant { get; set; } = null!;
}
