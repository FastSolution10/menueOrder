using AutoMapper;
using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Restaurants.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Restaurants.Queries.GetRestaurantById;

public class GetRestaurantByIdQueryHandler : IRequestHandler<GetRestaurantByIdQuery, RestaurantDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUser _currentUser;
    private readonly IMapper _mapper;

    public GetRestaurantByIdQueryHandler(IApplicationDbContext context, ICurrentUser currentUser, IMapper mapper)
    {
        _context = context;
        _currentUser = currentUser;
        _mapper = mapper;
    }

    public async Task<RestaurantDto> Handle(GetRestaurantByIdQuery request, CancellationToken cancellationToken)
    {
        var restaurant = await _context.Restaurants.AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Restaurant), request.Id);

        if (_currentUser.IsAuthenticated && _currentUser.RestaurantId != restaurant.Id)
        {
            throw new ForbiddenException("You cannot access a different restaurant.");
        }

        var dto = _mapper.Map<RestaurantDto>(restaurant);
        dto.BranchCount = await _context.Branches.AsNoTracking().CountAsync(b => b.RestaurantId == restaurant.Id, cancellationToken);
        return dto;
    }
}
