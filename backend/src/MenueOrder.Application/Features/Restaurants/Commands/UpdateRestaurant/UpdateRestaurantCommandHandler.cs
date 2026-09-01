using AutoMapper;
using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Restaurants.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Exceptions;
using MenueOrder.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Restaurants.Commands.UpdateRestaurant;

public class UpdateRestaurantCommandHandler : IRequestHandler<UpdateRestaurantCommand, RestaurantDto>
{
    private readonly IRepository<Restaurant> _repository;
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUser _currentUser;
    private readonly IMapper _mapper;

    public UpdateRestaurantCommandHandler(
        IRepository<Restaurant> repository,
        IApplicationDbContext context,
        ICurrentUser currentUser,
        IMapper mapper)
    {
        _repository = repository;
        _context = context;
        _currentUser = currentUser;
        _mapper = mapper;
    }

    public async Task<RestaurantDto> Handle(UpdateRestaurantCommand request, CancellationToken cancellationToken)
    {
        var restaurant = await _repository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Restaurant), request.Id);

        if (_currentUser.IsAuthenticated && _currentUser.RestaurantId != restaurant.Id)
        {
            throw new ForbiddenException("You cannot access a different restaurant.");
        }

        restaurant.Name = request.Name;
        restaurant.LegalName = request.LegalName;
        restaurant.LogoUrl = request.LogoUrl;
        restaurant.DefaultCurrency = request.DefaultCurrency.ToUpperInvariant();
        restaurant.UpdatedAt = DateTime.UtcNow;

        _repository.Update(restaurant);
        await _repository.SaveChangesAsync(cancellationToken);

        var dto = _mapper.Map<RestaurantDto>(restaurant);
        dto.BranchCount = await _context.Branches.AsNoTracking().CountAsync(b => b.RestaurantId == restaurant.Id, cancellationToken);
        return dto;
    }
}
