using AutoMapper;
using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Branches.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Exceptions;
using MenueOrder.Domain.Interfaces;

namespace MenueOrder.Application.Features.Branches.Commands.UpdateBranch;

public class UpdateBranchCommandHandler : IRequestHandler<UpdateBranchCommand, BranchDto>
{
    private readonly IRepository<Branch> _repository;
    private readonly ICurrentUser _currentUser;
    private readonly IMapper _mapper;

    public UpdateBranchCommandHandler(IRepository<Branch> repository, ICurrentUser currentUser, IMapper mapper)
    {
        _repository = repository;
        _currentUser = currentUser;
        _mapper = mapper;
    }

    public async Task<BranchDto> Handle(UpdateBranchCommand request, CancellationToken cancellationToken)
    {
        var branch = await _repository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Branch), request.Id);

        if (_currentUser.IsAuthenticated && _currentUser.RestaurantId != branch.RestaurantId)
        {
            throw new ForbiddenException("You cannot access a different restaurant.");
        }

        branch.Name = request.Name;
        branch.Address = request.Address;
        branch.City = request.City;
        branch.Latitude = request.Latitude;
        branch.Longitude = request.Longitude;
        branch.GeofenceRadiusMeters = request.GeofenceRadiusMeters;
        branch.TaxRatePercent = request.TaxRatePercent;
        branch.ServiceChargePercent = request.ServiceChargePercent;
        branch.CurrencyOverride = string.IsNullOrWhiteSpace(request.CurrencyOverride) ? null : request.CurrencyOverride.ToUpperInvariant();
        branch.MaxOrdersPerCustomerSessionPerWindow = request.MaxOrdersPerCustomerSessionPerWindow;
        branch.RateLimitWindowMinutes = request.RateLimitWindowMinutes;
        branch.OpeningHours = request.OpeningHours?.Select(h => new OpeningHour
        {
            Day = h.Day,
            Open = h.Open,
            Close = h.Close,
            Closed = h.Closed,
        }).ToList() ?? new List<OpeningHour>();
        branch.UpdatedAt = DateTime.UtcNow;

        _repository.Update(branch);
        await _repository.SaveChangesAsync(cancellationToken);

        return _mapper.Map<BranchDto>(branch);
    }
}
