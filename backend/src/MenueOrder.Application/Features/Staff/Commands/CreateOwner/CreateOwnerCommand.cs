using MediatR;
using MenueOrder.Application.Features.Staff.DTOs;

namespace MenueOrder.Application.Features.Staff.Commands.CreateOwner;

/// <summary>
/// One-time bootstrap: creates the Owner account for a restaurant. Not part of the Add/Edit User dialog —
/// the Role dropdown there deliberately excludes Owner (see feature 02, Add/Edit User dialog). Unauthenticated
/// by design (there's no Owner yet to authorize against) but only succeeds while the restaurant has none.
/// </summary>
public record CreateOwnerCommand(Guid RestaurantId, string Name, string Email, string Password) : IRequest<StaffUserDto>;
