using MediatR;
using MenueOrder.Application.Features.Staff.DTOs;

namespace MenueOrder.Application.Features.Staff.Commands.ResetStaffUserPassword;

public record ResetStaffUserPasswordCommand(Guid StaffUserId) : IRequest<StaffUserDto>;
