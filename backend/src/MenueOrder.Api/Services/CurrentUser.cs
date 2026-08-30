using System.Security.Claims;
using System.Text.Json;
using MenueOrder.Application.Common;
using MenueOrder.Domain.Enums;

namespace MenueOrder.Api.Services;

public class CurrentUser : ICurrentUser
{
    private readonly Lazy<List<CurrentUserAssignment>> _assignments;

    public CurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        var user = httpContextAccessor.HttpContext?.User;
        IsAuthenticated = user?.Identity?.IsAuthenticated ?? false;

        var userIdClaim = user?.FindFirstValue(ClaimTypes.NameIdentifier);
        UserId = Guid.TryParse(userIdClaim, out var userId) ? userId : null;

        var restaurantIdClaim = user?.FindFirstValue("restaurantId");
        RestaurantId = Guid.TryParse(restaurantIdClaim, out var restaurantId) ? restaurantId : null;

        _assignments = new Lazy<List<CurrentUserAssignment>>(() => ParseAssignments(user?.FindFirstValue("assignments")));
    }

    public bool IsAuthenticated { get; }
    public Guid? UserId { get; }
    public Guid? RestaurantId { get; }
    public IReadOnlyList<CurrentUserAssignment> Assignments => _assignments.Value;

    public bool HasRole(Role role) => Assignments.Any(a => a.Role == role);

    public bool HasRoleForBranch(Role role, Guid branchId) =>
        Assignments.Any(a => a.Role == role && a.BranchId == branchId);

    public bool IsOwnerOfRestaurant(Guid restaurantId) => RestaurantId == restaurantId && HasRole(Role.Owner);

    private static List<CurrentUserAssignment> ParseAssignments(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return new List<CurrentUserAssignment>();
        }

        using var document = JsonDocument.Parse(json);
        var result = new List<CurrentUserAssignment>();
        foreach (var element in document.RootElement.EnumerateArray())
        {
            var role = Enum.Parse<Role>(element.GetProperty("role").GetString()!);
            Guid? branchId = element.GetProperty("branchId").ValueKind == JsonValueKind.Null
                ? null
                : element.GetProperty("branchId").GetGuid();
            var stationIds = element.GetProperty("stationIds").EnumerateArray().Select(e => e.GetGuid()).ToList();
            result.Add(new CurrentUserAssignment(role, branchId, stationIds));
        }

        return result;
    }
}
