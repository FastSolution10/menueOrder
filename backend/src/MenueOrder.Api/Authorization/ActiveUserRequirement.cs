using System.Security.Claims;
using MenueOrder.Application.Common;
using MenueOrder.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Api.Authorization;

/// <summary>
/// Re-checks the staff user's Status on every authenticated request, so a Suspend takes effect immediately
/// instead of waiting for the JWT to expire (feature 02: "immediately revoking their session/login").
/// </summary>
public class ActiveUserRequirement : IAuthorizationRequirement
{
}

public class ActiveUserAuthorizationHandler : AuthorizationHandler<ActiveUserRequirement>
{
    private readonly IApplicationDbContext _context;

    public ActiveUserAuthorizationHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, ActiveUserRequirement requirement)
    {
        var userIdClaim = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            return;
        }

        var status = await _context.StaffUsers.AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => (StaffUserStatus?)u.Status)
            .FirstOrDefaultAsync();

        if (status == StaffUserStatus.Active)
        {
            context.Succeed(requirement);
        }
    }
}
