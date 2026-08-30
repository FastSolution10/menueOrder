using MediatR;
using MenueOrder.Application.Features.Staff.DTOs;

namespace MenueOrder.Application.Features.Staff.Commands.CreateStation;

public record CreateStationCommand(Guid BranchId, string Name) : IRequest<StationDto>;
