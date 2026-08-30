using MediatR;
using MenueOrder.Application.Features.Staff.DTOs;
using MenueOrder.Domain.Enums;

namespace MenueOrder.Application.Features.Staff.Commands.UpdateStaffUserRoles;

public record UpdateStaffUserRolesCommand(
    Guid StaffUserId,
    Role Role,
    List<Guid> BranchIds,
    List<Guid> StationIds) : IRequest<StaffUserDto>;
