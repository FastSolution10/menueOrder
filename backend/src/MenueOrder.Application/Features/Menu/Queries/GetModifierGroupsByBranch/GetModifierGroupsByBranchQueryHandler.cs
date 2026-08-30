using AutoMapper;
using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Menu.DTOs;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Menu.Queries.GetModifierGroupsByBranch;

public class GetModifierGroupsByBranchQueryHandler : IRequestHandler<GetModifierGroupsByBranchQuery, List<ModifierGroupDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetModifierGroupsByBranchQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<ModifierGroupDto>> Handle(GetModifierGroupsByBranchQuery request, CancellationToken cancellationToken)
    {
        var groups = await _context.ModifierGroups.AsNoTracking()
            .Include(g => g.Modifiers)
            .Where(g => g.BranchId == request.BranchId)
            .OrderBy(g => g.Name)
            .ToListAsync(cancellationToken);

        return groups.Select(g => _mapper.Map<ModifierGroupDto>(g)).ToList();
    }
}
