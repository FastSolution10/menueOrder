using AutoMapper;
using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Menu.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using MenueOrder.Domain.Interfaces;

namespace MenueOrder.Application.Features.Menu.Commands.ToggleMenuItemAvailability;

public class ToggleMenuItemAvailabilityCommandHandler : IRequestHandler<ToggleMenuItemAvailabilityCommand, MenuItemDto>
{
    private readonly IRepository<MenuItem> _itemRepository;
    private readonly ICurrentUser _currentUser;
    private readonly IMapper _mapper;
    private readonly IRealtimeNotifier _notifier;

    public ToggleMenuItemAvailabilityCommandHandler(IRepository<MenuItem> itemRepository, ICurrentUser currentUser, IMapper mapper, IRealtimeNotifier notifier)
    {
        _itemRepository = itemRepository;
        _currentUser = currentUser;
        _mapper = mapper;
        _notifier = notifier;
    }

    public async Task<MenuItemDto> Handle(ToggleMenuItemAvailabilityCommand request, CancellationToken cancellationToken)
    {
        var item = await _itemRepository.GetByIdAsync(request.ItemId, cancellationToken)
            ?? throw new NotFoundException(nameof(MenuItem), request.ItemId);

        // Captain can 86 an item mid-shift even though the rest of menu management is Owner/Admin only.
        if (!_currentUser.HasRole(Role.Owner)
            && !_currentUser.HasRoleForBranch(Role.Admin, item.BranchId)
            && !_currentUser.HasRoleForBranch(Role.Captain, item.BranchId))
        {
            throw new ForbiddenException("You can only manage the menu for branches you manage.");
        }

        item.Availability = item.Availability == MenuItemAvailability.TemporarilyUnavailable
            ? MenuItemAvailability.Available
            : MenuItemAvailability.TemporarilyUnavailable;

        _itemRepository.Update(item);
        await _itemRepository.SaveChangesAsync(cancellationToken);

        await _notifier.NotifyBranchAsync(item.BranchId, "ItemAvailabilityChanged", new { item.Id, Availability = item.Availability.ToString() }, cancellationToken);

        return _mapper.Map<MenuItemDto>(item);
    }
}
