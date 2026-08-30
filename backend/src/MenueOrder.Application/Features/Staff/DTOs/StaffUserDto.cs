namespace MenueOrder.Application.Features.Staff.DTOs;

public class StaffUserDto
{
    public Guid Id { get; set; }
    public Guid RestaurantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime? LastLoginAt { get; set; }
    public List<StaffAssignmentDto> Assignments { get; set; } = new();

    /// <summary>Only ever populated on the response to Create/Reset Password — shown once, never stored in plaintext.</summary>
    public string? TemporaryPassword { get; set; }
}
