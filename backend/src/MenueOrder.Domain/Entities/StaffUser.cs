using MenueOrder.Domain.Common;
using MenueOrder.Domain.Enums;

namespace MenueOrder.Domain.Entities;

/// <summary>A logged-in staff account (Owner/Admin/Captain/Kitchen). Never used for the guest Client role.</summary>
public class StaffUser : BaseEntity
{
    public Guid RestaurantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
    public StaffUserStatus Status { get; set; } = StaffUserStatus.Active;
    public DateTime? LastLoginAt { get; set; }

    public Restaurant Restaurant { get; set; } = null!;
    public List<StaffAssignment> Assignments { get; set; } = new();
}
