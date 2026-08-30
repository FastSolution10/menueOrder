namespace MenueOrder.Application.Features.Restaurants.DTOs;

public class RestaurantDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? LegalName { get; set; }
    public string? LogoUrl { get; set; }
    public string DefaultCurrency { get; set; } = string.Empty;
    public int BranchCount { get; set; }
}
