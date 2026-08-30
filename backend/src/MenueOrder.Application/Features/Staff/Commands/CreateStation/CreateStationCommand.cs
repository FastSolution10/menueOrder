using MediatR;
using MenueOrder.Application.Features.Staff.DTOs;
using MenueOrder.Domain.Enums;

namespace MenueOrder.Application.Features.Staff.Commands.CreateStation;

public record CreateStationCommand(Guid BranchId, string Name, StationOutputMode OutputMode) : IRequest<StationDto>;
