using MediatR;
using MenueOrder.Application.Features.Staff.DTOs;

namespace MenueOrder.Application.Features.Staff.Queries.GetStationsByBranch;

public record GetStationsByBranchQuery(Guid BranchId) : IRequest<List<StationDto>>;
