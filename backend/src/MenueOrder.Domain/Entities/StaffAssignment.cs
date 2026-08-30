using MenueOrder.Domain.Common;
using MenueOrder.Domain.Enums;

namespace MenueOrder.Domain.Entities;

/// <summary>
/// One role grant for a staff user. BranchId is null only for Owner, whose scope is the whole restaurant.
/// Stations are only ever populated when Role is Kitchen.
/// </summary>
public class StaffAssignment : BaseEntity
{
    public Guid StaffUserId { get; set; }
    public Role Role { get; set; }
    public Guid? BranchId { get; set; }

    public StaffUser StaffUser { get; set; } = null!;
    public Branch? Branch { get; set; }
    public List<Station> Stations { get; set; } = new();
}
