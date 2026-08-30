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

    /// <summary>Which prep station this item routes to once approved — set by Owner/Admin in the Item Editor.</summary>
    public Guid? StationId { get; set; }

    public Branch Branch { get; set; } = null!;
    public MenuCategory Category { get; set; } = null!;
    public Station? Station { get; set; }
    public List<ModifierGroup> ModifierGroups { get; set; } = new();
}
