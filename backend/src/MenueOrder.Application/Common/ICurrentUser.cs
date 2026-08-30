using MenueOrder.Domain.Enums;

namespace MenueOrder.Application.Common;

public record CurrentUserAssignment(Role Role, Guid? BranchId, IReadOnlyList<Guid> StationIds);

public interface ICurrentUser
{
    bool IsAuthenticated { get; }
    Guid? UserId { get; }
    Guid? RestaurantId { get; }
    IReadOnlyList<CurrentUserAssignment> Assignments { get; }

    bool HasRole(Role role);
    bool HasRoleForBranch(Role role, Guid branchId);
    bool IsOwnerOfRestaurant(Guid restaurantId);
}
