using AutoMapper;
using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Menu.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Menu.Commands.UpdateMenuItem;

public class UpdateMenuItemCommandHandler : IRequestHandler<UpdateMenuItemCommand, MenuItemDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUser _currentUser;
    private readonly IMapper _mapper;

    public UpdateMenuItemCommandHandler(IApplicationDbContext context, ICurrentUser currentUser, IMapper mapper)
    {
        _context = context;
        _currentUser = currentUser;
        _mapper = mapper;
    }

    public async Task<MenuItemDto> Handle(UpdateMenuItemCommand request, CancellationToken cancellationToken)
    {
        var item = await _context.MenuItems
            .Include(i => i.ModifierGroups)
            .Include(i => i.Station)
            .FirstOrDefaultAsync(i => i.Id == request.ItemId, cancellationToken)
            ?? throw new NotFoundException(nameof(MenuItem), request.ItemId);

        if (!_currentUser.HasRole(Role.Owner) && !_currentUser.HasRoleForBranch(Role.Admin, item.BranchId))
        {
            throw new ForbiddenException("You can only manage the menu for branches you manage.");
        }

        var category = await _context.MenuCategories.FirstOrDefaultAsync(c => c.Id == request.CategoryId && c.BranchId == item.BranchId, cancellationToken)
            ?? throw new NotFoundException(nameof(MenuCategory), request.CategoryId);

        var modifierGroups = await _context.ModifierGroups
            .Where(g => g.BranchId == item.BranchId && request.ModifierGroupIds.Contains(g.Id))
            .ToListAsync(cancellationToken);

        Station? station = null;
        if (request.StationId.HasValue)
        {
            station = await _context.Stations.FirstOrDefaultAsync(s => s.Id == request.StationId && s.BranchId == item.BranchId, cancellationToken)
                ?? throw new NotFoundException(nameof(Station), request.StationId);
        }

        item.CategoryId = category.Id;
        item.Name = request.Name;
        item.Description = request.Description;
        item.PhotoUrl = request.PhotoUrl;
        item.Price = request.Price;
        item.Availability = request.Availability;
        item.Station = station;
        item.ModifierGroups = modifierGroups;

        await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<MenuItemDto>(item);
    }
}
