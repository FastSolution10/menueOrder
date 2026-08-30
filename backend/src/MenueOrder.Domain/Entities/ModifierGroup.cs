using MenueOrder.Domain.Common;
using MenueOrder.Domain.Enums;

namespace MenueOrder.Domain.Entities;

public class ModifierGroup : BaseEntity
{
    public Guid BranchId { get; set; }
    public string Name { get; set; } = string.Empty;
    public ModifierSelectionType SelectionType { get; set; }
    public int MaxQuantity { get; set; } = 1;

    public Branch Branch { get; set; } = null!;
    public List<Modifier> Modifiers { get; set; } = new();
    public List<MenuItem> Items { get; set; } = new();
}
