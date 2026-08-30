using MenueOrder.Domain.Common;
using MenueOrder.Domain.Enums;

namespace MenueOrder.Domain.Entities;

public class Station : BaseEntity
{
    public Guid BranchId { get; set; }
    public string Name { get; set; } = string.Empty;
    public StationOutputMode OutputMode { get; set; } = StationOutputMode.Kds;

    public Branch Branch { get; set; } = null!;
    public List<StaffAssignment> Assignments { get; set; } = new();
}
