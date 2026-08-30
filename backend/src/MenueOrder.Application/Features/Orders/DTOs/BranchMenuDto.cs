namespace MenueOrder.Application.Features.Orders.DTOs;

public class BranchMenuModifierDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal PriceAdjustment { get; set; }
}

public class BranchMenuModifierGroupDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string SelectionType { get; set; } = string.Empty;
    public int MaxQuantity { get; set; }
    public List<BranchMenuModifierDto> Modifiers { get; set; } = new();
}

public class BranchMenuItemDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? PhotoUrl { get; set; }
    public decimal Price { get; set; }
    public List<BranchMenuModifierGroupDto> ModifierGroups { get; set; } = new();
}

public class BranchMenuCategoryDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<BranchMenuItemDto> Items { get; set; } = new();
}

public class BranchMenuDto
{
    public Guid BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public List<BranchMenuCategoryDto> Categories { get; set; } = new();
}
