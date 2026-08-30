using MediatR;
using MenueOrder.Application.Features.Staff.DTOs;
using MenueOrder.Domain.Enums;

namespace MenueOrder.Application.Features.Staff.Commands.UpdateStaffUserStatus;

public record UpdateStaffUserStatusCommand(Guid StaffUserId, StaffUserStatus Status) : IRequest<StaffUserDto>;
