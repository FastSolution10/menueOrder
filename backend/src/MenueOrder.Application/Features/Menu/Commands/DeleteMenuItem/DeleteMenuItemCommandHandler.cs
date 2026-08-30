using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using MenueOrder.Domain.Interfaces;

namespace MenueOrder.Application.Features.Menu.Commands.DeleteMenuItem;

public class DeleteMenuItemCommandHandler : IRequestHandler<DeleteMenuItemCommand>
{
    private readonly IRepository<MenuItem> _itemRepository;
    private readonly ICurrentUser _currentUser;

    public DeleteMenuItemCommandHandler(IRepository<MenuItem> itemRepository, ICurrentUser currentUser)
    {
        _itemRepository = itemRepository;
        _currentUser = currentUser;
    }

    public async Task Handle(DeleteMenuItemCommand request, CancellationToken cancellationToken)
    {
        var item = await _itemRepository.GetByIdAsync(request.ItemId, cancellationToken)
            ?? throw new NotFoundException(nameof(MenuItem), request.ItemId);

        if (!_currentUser.HasRole(Role.Owner) && !_currentUser.HasRoleForBranch(Role.Admin, item.BranchId))
        {
            throw new ForbiddenException("You can only manage the menu for branches you manage.");
        }

        _itemRepository.Remove(item);
        await _itemRepository.SaveChangesAsync(cancellationToken);
    }
}
