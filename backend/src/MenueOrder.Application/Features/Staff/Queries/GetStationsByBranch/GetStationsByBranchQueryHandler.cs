using AutoMapper;
using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Staff.DTOs;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Staff.Queries.GetStationsByBranch;

public class GetStationsByBranchQueryHandler : IRequestHandler<GetStationsByBranchQuery, List<StationDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetStationsByBranchQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<StationDto>> Handle(GetStationsByBranchQuery request, CancellationToken cancellationToken)
    {
        var stations = await _context.Stations.AsNoTracking()
            .Where(s => s.BranchId == request.BranchId)
            .OrderBy(s => s.Name)
            .ToListAsync(cancellationToken);

        return stations.Select(s => _mapper.Map<StationDto>(s)).ToList();
    }
}
