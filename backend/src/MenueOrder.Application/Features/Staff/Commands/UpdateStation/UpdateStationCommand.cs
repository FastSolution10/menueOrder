using MediatR;
using MenueOrder.Application.Features.Staff.DTOs;
using MenueOrder.Domain.Enums;

namespace MenueOrder.Application.Features.Staff.Commands.UpdateStation;

public record UpdateStationCommand(Guid StationId, string Name, StationOutputMode OutputMode) : IRequest<StationDto>;
