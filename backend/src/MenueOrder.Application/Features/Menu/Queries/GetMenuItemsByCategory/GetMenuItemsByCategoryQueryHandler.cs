using AutoMapper;
using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Menu.DTOs;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Menu.Queries.GetMenuItemsByCategory;

public class GetMenuItemsByCategoryQueryHandler : IRequestHandler<GetMenuItemsByCategoryQuery, List<MenuItemDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetMenuItemsByCategoryQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<MenuItemDto>> Handle(GetMenuItemsByCategoryQuery request, CancellationToken cancellationToken)
    {
        var items = await _context.MenuItems.AsNoTracking()
            .Include(i => i.ModifierGroups)
            .Include(i => i.Station)
            .Where(i => i.CategoryId == request.CategoryId)
            .OrderBy(i => i.Name)
            .ToListAsync(cancellationToken);

        return items.Select(i => _mapper.Map<MenuItemDto>(i)).ToList();
    }
}
