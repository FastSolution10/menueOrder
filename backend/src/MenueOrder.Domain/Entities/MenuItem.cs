using MenueOrder.Domain.Common;
using MenueOrder.Domain.Enums;

namespace MenueOrder.Domain.Entities;

public class MenuItem : BaseEntity
{
    public Guid BranchId { get; set; }
    public Guid CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? PhotoUrl { get; set; }
    public decimal Price { get; set; }
    public MenuItemAvailability Availability { get; set; } = MenuItemAvailability.Available;

    public Branch Branch { get; set; } = null!;
    public MenuCategory Category { get; set; } = null!;
    public List<ModifierGroup> ModifierGroups { get; set; } = new();
}
