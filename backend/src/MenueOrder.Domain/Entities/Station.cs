using MenueOrder.Domain.Common;

namespace MenueOrder.Domain.Entities;

// TODO(Feature 08): extend with OutputMode (KDS/Printer/Both) and printer configuration.
public class Station : BaseEntity
{
    public Guid BranchId { get; set; }
    public string Name { get; set; } = string.Empty;

    public Branch Branch { get; set; } = null!;
    public List<StaffAssignment> Assignments { get; set; } = new();
}
