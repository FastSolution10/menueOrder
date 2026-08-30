namespace MenueOrder.Application.Features.Staff.DTOs;

public class StationDto
{
    public Guid Id { get; set; }
    public Guid BranchId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string OutputMode { get; set; } = string.Empty;
}
