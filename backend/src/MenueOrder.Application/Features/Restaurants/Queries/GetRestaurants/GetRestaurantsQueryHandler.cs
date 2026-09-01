using AutoMapper;
using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Restaurants.DTOs;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Restaurants.Queries.GetRestaurants;

public class GetRestaurantsQueryHandler : IRequestHandler<GetRestaurantsQuery, PagedResult<RestaurantDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUser _currentUser;
    private readonly IMapper _mapper;

    public GetRestaurantsQueryHandler(IApplicationDbContext context, ICurrentUser currentUser, IMapper mapper)
    {
        _context = context;
        _currentUser = currentUser;
        _mapper = mapper;
    }

    public async Task<PagedResult<RestaurantDto>> Handle(GetRestaurantsQuery request, CancellationToken cancellationToken)
    {
        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);

        var query = _context.Restaurants.AsNoTracking().AsQueryable();

        // A logged-in Owner/Admin only ever sees their own restaurant; anonymous callers (onboarding a brand-new
        // restaurant, before any staff login exists) still see the full platform list.
        if (_currentUser.IsAuthenticated)
        {
            query = query.Where(r => r.Id == _currentUser.RestaurantId);
        }

        query = query.OrderByDescending(r => r.CreatedAt);

        var totalCount = await query.CountAsync(cancellationToken);
        var restaurants = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var restaurantIds = restaurants.Select(r => r.Id).ToList();
        var branchCounts = await _context.Branches.AsNoTracking()
            .Where(b => restaurantIds.Contains(b.RestaurantId))
            .GroupBy(b => b.RestaurantId)
            .Select(g => new { RestaurantId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.RestaurantId, x => x.Count, cancellationToken);

        var items = restaurants.Select(r =>
        {
            var dto = _mapper.Map<RestaurantDto>(r);
            dto.BranchCount = branchCounts.GetValueOrDefault(r.Id);
            return dto;
        }).ToList();

        return new PagedResult<RestaurantDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
        };
    }
}
