namespace MenueOrder.Application.Features.Staff.DTOs;

public class StaffAssignmentDto
{
    public Guid Id { get; set; }
    public string Role { get; set; } = string.Empty;

    /// <summary>Null when Role is Owner — Owner is scoped to the whole restaurant.</summary>
    public Guid? BranchId { get; set; }
    public string? BranchName { get; set; }

    public List<Guid> StationIds { get; set; } = new();
    public List<string> StationNames { get; set; } = new();
}
