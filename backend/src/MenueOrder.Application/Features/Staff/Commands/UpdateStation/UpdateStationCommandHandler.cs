using AutoMapper;
using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Staff.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using MenueOrder.Domain.Interfaces;

namespace MenueOrder.Application.Features.Staff.Commands.UpdateStation;

public class UpdateStationCommandHandler : IRequestHandler<UpdateStationCommand, StationDto>
{
    private readonly IRepository<Station> _stationRepository;
    private readonly ICurrentUser _currentUser;
    private readonly IMapper _mapper;

    public UpdateStationCommandHandler(IRepository<Station> stationRepository, ICurrentUser currentUser, IMapper mapper)
    {
        _stationRepository = stationRepository;
        _currentUser = currentUser;
        _mapper = mapper;
    }

    public async Task<StationDto> Handle(UpdateStationCommand request, CancellationToken cancellationToken)
    {
        var station = await _stationRepository.GetByIdAsync(request.StationId, cancellationToken)
            ?? throw new NotFoundException(nameof(Station), request.StationId);

        if (!_currentUser.HasRole(Role.Owner) && !_currentUser.HasRoleForBranch(Role.Admin, station.BranchId))
        {
            throw new ForbiddenException("You can only manage stations for branches you manage.");
        }

        station.Name = request.Name;
        station.OutputMode = request.OutputMode;

        _stationRepository.Update(station);
        await _stationRepository.SaveChangesAsync(cancellationToken);

        return _mapper.Map<StationDto>(station);
    }
}
