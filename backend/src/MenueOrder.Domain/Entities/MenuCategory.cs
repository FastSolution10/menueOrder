using MenueOrder.Domain.Common;

namespace MenueOrder.Domain.Entities;

public class MenuCategory : BaseEntity
{
    public Guid BranchId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int SortOrder { get; set; }

    public Branch Branch { get; set; } = null!;
    public List<MenuItem> Items { get; set; } = new();
}
