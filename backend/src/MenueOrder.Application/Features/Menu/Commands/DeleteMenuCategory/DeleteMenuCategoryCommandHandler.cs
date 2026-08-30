using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using MenueOrder.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Menu.Commands.DeleteMenuCategory;

public class DeleteMenuCategoryCommandHandler : IRequestHandler<DeleteMenuCategoryCommand>
{
    private readonly IApplicationDbContext _context;
    private readonly IRepository<MenuCategory> _categoryRepository;
    private readonly ICurrentUser _currentUser;

    public DeleteMenuCategoryCommandHandler(IApplicationDbContext context, IRepository<MenuCategory> categoryRepository, ICurrentUser currentUser)
    {
        _context = context;
        _categoryRepository = categoryRepository;
        _currentUser = currentUser;
    }

    public async Task Handle(DeleteMenuCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await _categoryRepository.GetByIdAsync(request.CategoryId, cancellationToken)
            ?? throw new NotFoundException(nameof(MenuCategory), request.CategoryId);

        if (!_currentUser.HasRole(Role.Owner) && !_currentUser.HasRoleForBranch(Role.Admin, category.BranchId))
        {
            throw new ForbiddenException("You can only manage the menu for branches you manage.");
        }

        var hasItems = await _context.MenuItems.AnyAsync(i => i.CategoryId == category.Id, cancellationToken);
        if (hasItems)
        {
            throw new ConflictException("This category has items in it — remove or move them before deleting the category.");
        }

        _categoryRepository.Remove(category);
        await _categoryRepository.SaveChangesAsync(cancellationToken);
    }
}
