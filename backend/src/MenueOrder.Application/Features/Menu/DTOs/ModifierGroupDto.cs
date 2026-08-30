namespace MenueOrder.Application.Features.Menu.DTOs;

public class ModifierGroupDto
{
    public Guid Id { get; set; }
    public Guid BranchId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string SelectionType { get; set; } = string.Empty;
    public int MaxQuantity { get; set; }
    public List<ModifierDto> Modifiers { get; set; } = new();
}
