using MediatR;
using MenueOrder.Application.Features.Staff.DTOs;
using MenueOrder.Domain.Enums;

namespace MenueOrder.Application.Features.Staff.Commands.CreateStaffUser;

public record CreateStaffUserCommand(
    Guid RestaurantId,
    string Name,
    string? Email,
    string? Phone,
    Role Role,
    List<Guid> BranchIds,
    List<Guid> StationIds) : IRequest<StaffUserDto>;
