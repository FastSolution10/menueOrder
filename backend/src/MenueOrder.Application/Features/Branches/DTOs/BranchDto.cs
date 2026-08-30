namespace MenueOrder.Application.Features.Branches.DTOs;

public class BranchDto
{
    public Guid Id { get; set; }
    public Guid RestaurantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public int GeofenceRadiusMeters { get; set; }
    public decimal TaxRatePercent { get; set; }
    public decimal ServiceChargePercent { get; set; }
    public string? CurrencyOverride { get; set; }
    public List<OpeningHourDto> OpeningHours { get; set; } = new();
    public int MaxOrdersPerCustomerSessionPerWindow { get; set; }
    public int RateLimitWindowMinutes { get; set; }
    public int TableCount { get; set; }
    public int MenuItemCount { get; set; }
}
