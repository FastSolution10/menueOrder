using AutoMapper;
using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Menu.DTOs;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Menu.Commands.ReorderMenuCategories;

public class ReorderMenuCategoriesCommandHandler : IRequestHandler<ReorderMenuCategoriesCommand, List<MenuCategoryDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUser _currentUser;
    private readonly IMapper _mapper;

    public ReorderMenuCategoriesCommandHandler(IApplicationDbContext context, ICurrentUser currentUser, IMapper mapper)
    {
        _context = context;
        _currentUser = currentUser;
        _mapper = mapper;
    }

    public async Task<List<MenuCategoryDto>> Handle(ReorderMenuCategoriesCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUser.HasRole(Role.Owner) && !_currentUser.HasRoleForBranch(Role.Admin, request.BranchId))
        {
            throw new ForbiddenException("You can only manage the menu for branches you manage.");
        }

        var categories = await _context.MenuCategories
            .Include(c => c.Items)
            .Where(c => c.BranchId == request.BranchId)
            .ToListAsync(cancellationToken);

        var categoryMap = categories.ToDictionary(c => c.Id);
        if (request.OrderedCategoryIds.Count != categories.Count || request.OrderedCategoryIds.Any(id => !categoryMap.ContainsKey(id)))
        {
            throw new ConflictException("The category order must include every category in this branch exactly once.");
        }

        for (var i = 0; i < request.OrderedCategoryIds.Count; i++)
        {
            categoryMap[request.OrderedCategoryIds[i]].SortOrder = i;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return categories.OrderBy(c => c.SortOrder).Select(c => _mapper.Map<MenuCategoryDto>(c)).ToList();
    }
}
