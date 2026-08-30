using AutoMapper;
using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Menu.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Menu.Commands.CreateMenuItem;

public class CreateMenuItemCommandHandler : IRequestHandler<CreateMenuItemCommand, MenuItemDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUser _currentUser;
    private readonly IMapper _mapper;

    public CreateMenuItemCommandHandler(IApplicationDbContext context, ICurrentUser currentUser, IMapper mapper)
    {
        _context = context;
        _currentUser = currentUser;
        _mapper = mapper;
    }

    public async Task<MenuItemDto> Handle(CreateMenuItemCommand request, CancellationToken cancellationToken)
    {
        var branch = await _context.Branches.FirstOrDefaultAsync(b => b.Id == request.BranchId, cancellationToken)
            ?? throw new NotFoundException(nameof(Branch), request.BranchId);

        if (!_currentUser.HasRole(Role.Owner) && !_currentUser.HasRoleForBranch(Role.Admin, branch.Id))
        {
            throw new ForbiddenException("You can only manage the menu for branches you manage.");
        }

        var category = await _context.MenuCategories.FirstOrDefaultAsync(c => c.Id == request.CategoryId && c.BranchId == branch.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(MenuCategory), request.CategoryId);

        var modifierGroups = await _context.ModifierGroups
            .Where(g => g.BranchId == branch.Id && request.ModifierGroupIds.Contains(g.Id))
            .ToListAsync(cancellationToken);

        Station? station = null;
        if (request.StationId.HasValue)
        {
            station = await _context.Stations.FirstOrDefaultAsync(s => s.Id == request.StationId && s.BranchId == branch.Id, cancellationToken)
                ?? throw new NotFoundException(nameof(Station), request.StationId);
        }

        var item = new MenuItem
        {
            BranchId = branch.Id,
            CategoryId = category.Id,
            Name = request.Name,
            Description = request.Description,
            PhotoUrl = request.PhotoUrl,
            Price = request.Price,
            Availability = MenuItemAvailability.Available,
            Station = station,
            ModifierGroups = modifierGroups,
        };

        _context.MenuItems.Add(item);
        await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<MenuItemDto>(item);
    }
}
