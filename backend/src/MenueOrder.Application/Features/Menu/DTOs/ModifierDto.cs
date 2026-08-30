namespace MenueOrder.Application.Features.Menu.DTOs;

public class ModifierDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal PriceAdjustment { get; set; }
    public bool IsAvailable { get; set; }
}
