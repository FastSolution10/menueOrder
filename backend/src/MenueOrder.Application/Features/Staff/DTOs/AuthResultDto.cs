namespace MenueOrder.Application.Features.Staff.DTOs;

public class AuthResultDto
{
    public string AccessToken { get; set; } = string.Empty;
    public DateTime ExpiresAtUtc { get; set; }
    public StaffUserDto User { get; set; } = null!;
}
