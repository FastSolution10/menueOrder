using MediatR;
using MenueOrder.Application.Features.Staff.DTOs;

namespace MenueOrder.Application.Features.Staff.Queries.GetStaffUserById;

public record GetStaffUserByIdQuery(Guid Id) : IRequest<StaffUserDto>;
