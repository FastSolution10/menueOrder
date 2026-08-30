using AutoMapper;
using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Tables.DTOs;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Tables.Queries.GetTablesByBranch;

public class GetTablesByBranchQueryHandler : IRequestHandler<GetTablesByBranchQuery, List<TableDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetTablesByBranchQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<TableDto>> Handle(GetTablesByBranchQuery request, CancellationToken cancellationToken)
    {
        var tables = await _context.Tables.AsNoTracking()
            .Where(t => t.BranchId == request.BranchId)
            .OrderBy(t => t.TableNumber)
            .ToListAsync(cancellationToken);

        return tables.Select(t => _mapper.Map<TableDto>(t)).ToList();
    }
}
