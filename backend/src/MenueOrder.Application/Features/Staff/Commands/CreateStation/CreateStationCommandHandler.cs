using AutoMapper;
using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Staff.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using MenueOrder.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Staff.Commands.CreateStation;

public class CreateStationCommandHandler : IRequestHandler<CreateStationCommand, StationDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IRepository<Station> _stationRepository;
    private readonly ICurrentUser _currentUser;
    private readonly IMapper _mapper;

    public CreateStationCommandHandler(
        IApplicationDbContext context,
        IRepository<Station> stationRepository,
        ICurrentUser currentUser,
        IMapper mapper)
    {
        _context = context;
        _stationRepository = stationRepository;
        _currentUser = currentUser;
        _mapper = mapper;
    }

    public async Task<StationDto> Handle(CreateStationCommand request, CancellationToken cancellationToken)
    {
        var branch = await _context.Branches.FirstOrDefaultAsync(b => b.Id == request.BranchId, cancellationToken)
            ?? throw new NotFoundException(nameof(Branch), request.BranchId);

        if (!_currentUser.HasRole(Role.Owner) && !_currentUser.HasRoleForBranch(Role.Admin, branch.Id))
        {
            throw new ForbiddenException("You can only manage stations for branches you manage.");
        }

        var station = new Station { BranchId = branch.Id, Name = request.Name, OutputMode = request.OutputMode };
        await _stationRepository.AddAsync(station, cancellationToken);
        await _stationRepository.SaveChangesAsync(cancellationToken);

        return _mapper.Map<StationDto>(station);
    }
}
