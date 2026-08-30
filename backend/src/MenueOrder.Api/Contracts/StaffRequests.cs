using MenueOrder.Domain.Enums;

namespace MenueOrder.Api.Contracts;

/// <summary>Payload for the Add User dialog. Role excludes Owner — Owner accounts are bootstrapped separately.</summary>
public record CreateStaffUserRequest(
    string Name,
    string? Email,
    string? Phone,
    Role Role,
    List<Guid> BranchIds,
    List<Guid>? StationIds);

/// <summary>Payload for the Edit User dialog's role/branch/station section.</summary>
public record UpdateStaffUserRolesRequest(Role Role, List<Guid> BranchIds, List<Guid>? StationIds);

/// <summary>Payload for suspending or reactivating a staff user.</summary>
public record StaffUserStatusRequest(string Status);

/// <summary>Payload to bootstrap the Owner account for a restaurant.</summary>
public record CreateOwnerRequest(string Name, string Email, string Password);

/// <summary>Payload for the Staff Login screen.</summary>
public record LoginRequest(string EmailOrPhone, string Password);

/// <summary>Payload for creating a station under a branch.</summary>
public record CreateStationRequest(string Name, StationOutputMode OutputMode);

/// <summary>Payload for renaming a station or changing its output mode.</summary>
public record UpdateStationRequest(string Name, StationOutputMode OutputMode);
