using AutoMapper;
using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Branches.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using MenueOrder.Domain.Interfaces;

namespace MenueOrder.Application.Features.Branches.Commands.CreateBranch;

public class CreateBranchCommandHandler : IRequestHandler<CreateBranchCommand, BranchDto>
{
    private readonly IRepository<Branch> _branchRepository;
    private readonly IRepository<Restaurant> _restaurantRepository;
    private readonly ICurrentUser _currentUser;
    private readonly IMapper _mapper;

    public CreateBranchCommandHandler(
        IRepository<Branch> branchRepository,
        IRepository<Restaurant> restaurantRepository,
        ICurrentUser currentUser,
        IMapper mapper)
    {
        _branchRepository = branchRepository;
        _restaurantRepository = restaurantRepository;
        _currentUser = currentUser;
        _mapper = mapper;
    }

    public async Task<BranchDto> Handle(CreateBranchCommand request, CancellationToken cancellationToken)
    {
        if (_currentUser.IsAuthenticated && _currentUser.RestaurantId != request.RestaurantId)
        {
            throw new ForbiddenException("You cannot access a different restaurant.");
        }

        var restaurant = await _restaurantRepository.GetByIdAsync(request.RestaurantId, cancellationToken)
            ?? throw new NotFoundException(nameof(Restaurant), request.RestaurantId);

        var branch = new Branch
        {
            RestaurantId = restaurant.Id,
            Name = request.Name,
            Address = request.Address,
            City = request.City,
            Status = BranchStatus.Active,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            GeofenceRadiusMeters = request.GeofenceRadiusMeters,
            TaxRatePercent = request.TaxRatePercent,
            ServiceChargePercent = request.ServiceChargePercent,
            CurrencyOverride = string.IsNullOrWhiteSpace(request.CurrencyOverride) ? null : request.CurrencyOverride.ToUpperInvariant(),
            MaxOrdersPerCustomerSessionPerWindow = request.MaxOrdersPerCustomerSessionPerWindow,
            RateLimitWindowMinutes = request.RateLimitWindowMinutes,
            OpeningHours = request.OpeningHours?.Select(h => new OpeningHour
            {
                Day = h.Day,
                Open = h.Open,
                Close = h.Close,
                Closed = h.Closed,
            }).ToList() ?? new List<OpeningHour>(),
        };

        await _branchRepository.AddAsync(branch, cancellationToken);
        await _branchRepository.SaveChangesAsync(cancellationToken);

        return _mapper.Map<BranchDto>(branch);
    }
}
