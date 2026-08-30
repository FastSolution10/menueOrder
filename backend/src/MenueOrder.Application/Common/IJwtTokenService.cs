using MenueOrder.Domain.Entities;

namespace MenueOrder.Application.Common;

public record AuthToken(string AccessToken, DateTime ExpiresAtUtc);

public interface IJwtTokenService
{
    AuthToken GenerateToken(StaffUser user, IReadOnlyList<StaffAssignment> assignments);
}
