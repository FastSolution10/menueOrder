namespace MenueOrder.Application.Features.Menu.DTOs;

public class MenuItemDto
{
    public Guid Id { get; set; }
    public Guid BranchId { get; set; }
    public Guid CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? PhotoUrl { get; set; }
    public decimal Price { get; set; }
    public string Availability { get; set; } = string.Empty;
    public Guid? StationId { get; set; }
    public string? StationName { get; set; }
    public List<Guid> ModifierGroupIds { get; set; } = new();
    public List<string> ModifierGroupNames { get; set; } = new();
}
