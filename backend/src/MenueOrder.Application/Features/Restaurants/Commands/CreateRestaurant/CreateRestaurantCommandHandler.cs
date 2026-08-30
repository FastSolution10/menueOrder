using AutoMapper;
using MediatR;
using MenueOrder.Application.Features.Restaurants.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Interfaces;

namespace MenueOrder.Application.Features.Restaurants.Commands.CreateRestaurant;

public class CreateRestaurantCommandHandler : IRequestHandler<CreateRestaurantCommand, RestaurantDto>
{
    private readonly IRepository<Restaurant> _repository;
    private readonly IMapper _mapper;

    public CreateRestaurantCommandHandler(IRepository<Restaurant> repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<RestaurantDto> Handle(CreateRestaurantCommand request, CancellationToken cancellationToken)
    {
        var restaurant = new Restaurant
        {
            Name = request.Name,
            LegalName = request.LegalName,
            LogoUrl = request.LogoUrl,
            DefaultCurrency = request.DefaultCurrency.ToUpperInvariant(),
        };

        await _repository.AddAsync(restaurant, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        var dto = _mapper.Map<RestaurantDto>(restaurant);
        dto.BranchCount = 0;
        return dto;
    }
}
