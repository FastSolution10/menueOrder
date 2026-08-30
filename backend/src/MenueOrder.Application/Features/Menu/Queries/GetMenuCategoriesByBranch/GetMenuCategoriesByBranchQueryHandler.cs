using AutoMapper;
using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Menu.DTOs;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Menu.Queries.GetMenuCategoriesByBranch;

public class GetMenuCategoriesByBranchQueryHandler : IRequestHandler<GetMenuCategoriesByBranchQuery, List<MenuCategoryDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetMenuCategoriesByBranchQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<MenuCategoryDto>> Handle(GetMenuCategoriesByBranchQuery request, CancellationToken cancellationToken)
    {
        var categories = await _context.MenuCategories.AsNoTracking()
            .Include(c => c.Items)
            .Where(c => c.BranchId == request.BranchId)
            .OrderBy(c => c.SortOrder)
            .ToListAsync(cancellationToken);

        return categories.Select(c => _mapper.Map<MenuCategoryDto>(c)).ToList();
    }
}
