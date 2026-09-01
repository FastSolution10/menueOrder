using AutoMapper;
using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Branches.DTOs;
using MenueOrder.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Branches.Queries.GetBranchesByRestaurant;

public class GetBranchesByRestaurantQueryHandler : IRequestHandler<GetBranchesByRestaurantQuery, PagedResult<BranchDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUser _currentUser;
    private readonly IMapper _mapper;

    public GetBranchesByRestaurantQueryHandler(IApplicationDbContext context, ICurrentUser currentUser, IMapper mapper)
    {
        _context = context;
        _currentUser = currentUser;
        _mapper = mapper;
    }

    public async Task<PagedResult<BranchDto>> Handle(GetBranchesByRestaurantQuery request, CancellationToken cancellationToken)
    {
        if (_currentUser.IsAuthenticated && _currentUser.RestaurantId != request.RestaurantId)
        {
            throw new ForbiddenException("You cannot access a different restaurant.");
        }

        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);

        var query = _context.Branches.AsNoTracking()
            .Where(b => b.RestaurantId == request.RestaurantId)
            .OrderBy(b => b.Name);

        var totalCount = await query.CountAsync(cancellationToken);
        var branches = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<BranchDto>
        {
            Items = branches.Select(b => _mapper.Map<BranchDto>(b)).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
        };
    }
}
