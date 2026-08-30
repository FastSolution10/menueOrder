namespace MenueOrder.Application.Features.Menu.DTOs;

public class MenuCategoryDto
{
    public Guid Id { get; set; }
    public Guid BranchId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public int ItemCount { get; set; }
}
