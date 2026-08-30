using AutoMapper;
using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Menu.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using MenueOrder.Domain.Interfaces;

namespace MenueOrder.Application.Features.Menu.Commands.UpdateMenuCategory;

public class UpdateMenuCategoryCommandHandler : IRequestHandler<UpdateMenuCategoryCommand, MenuCategoryDto>
{
    private readonly IRepository<MenuCategory> _categoryRepository;
    private readonly ICurrentUser _currentUser;
    private readonly IMapper _mapper;

    public UpdateMenuCategoryCommandHandler(IRepository<MenuCategory> categoryRepository, ICurrentUser currentUser, IMapper mapper)
    {
        _categoryRepository = categoryRepository;
        _currentUser = currentUser;
        _mapper = mapper;
    }

    public async Task<MenuCategoryDto> Handle(UpdateMenuCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await _categoryRepository.GetByIdAsync(request.CategoryId, cancellationToken)
            ?? throw new NotFoundException(nameof(MenuCategory), request.CategoryId);

        if (!_currentUser.HasRole(Role.Owner) && !_currentUser.HasRoleForBranch(Role.Admin, category.BranchId))
        {
            throw new ForbiddenException("You can only manage the menu for branches you manage.");
        }

        category.Name = request.Name;

        _categoryRepository.Update(category);
        await _categoryRepository.SaveChangesAsync(cancellationToken);

        return _mapper.Map<MenuCategoryDto>(category);
    }
}
