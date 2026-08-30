using AutoMapper;
using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Menu.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Menu.Commands.CreateMenuCategory;

public class CreateMenuCategoryCommandHandler : IRequestHandler<CreateMenuCategoryCommand, MenuCategoryDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUser _currentUser;
    private readonly IMapper _mapper;

    public CreateMenuCategoryCommandHandler(IApplicationDbContext context, ICurrentUser currentUser, IMapper mapper)
    {
        _context = context;
        _currentUser = currentUser;
        _mapper = mapper;
    }

    public async Task<MenuCategoryDto> Handle(CreateMenuCategoryCommand request, CancellationToken cancellationToken)
    {
        var branch = await _context.Branches.FirstOrDefaultAsync(b => b.Id == request.BranchId, cancellationToken)
            ?? throw new NotFoundException(nameof(Branch), request.BranchId);

        if (!_currentUser.HasRole(Role.Owner) && !_currentUser.HasRoleForBranch(Role.Admin, branch.Id))
        {
            throw new ForbiddenException("You can only manage the menu for branches you manage.");
        }

        var maxSortOrder = await _context.MenuCategories
            .Where(c => c.BranchId == branch.Id)
            .Select(c => (int?)c.SortOrder)
            .MaxAsync(cancellationToken);

        var category = new MenuCategory
        {
            BranchId = branch.Id,
            Name = request.Name,
            SortOrder = (maxSortOrder ?? -1) + 1,
        };

        _context.MenuCategories.Add(category);
        await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<MenuCategoryDto>(category);
    }
}
