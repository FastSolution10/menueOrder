using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Orders.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Orders.Queries.GetBranchMenu;

public class GetBranchMenuQueryHandler : IRequestHandler<GetBranchMenuQuery, BranchMenuDto>
{
    private readonly IApplicationDbContext _context;

    public GetBranchMenuQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<BranchMenuDto> Handle(GetBranchMenuQuery request, CancellationToken cancellationToken)
    {
        var branch = await _context.Branches.AsNoTracking().FirstOrDefaultAsync(b => b.Id == request.BranchId, cancellationToken)
            ?? throw new NotFoundException(nameof(Branch), request.BranchId);

        var categories = await _context.MenuCategories.AsNoTracking()
            .Include(c => c.Items).ThenInclude(i => i.ModifierGroups).ThenInclude(g => g.Modifiers)
            .Where(c => c.BranchId == request.BranchId)
            .OrderBy(c => c.SortOrder)
            .ToListAsync(cancellationToken);

        return new BranchMenuDto
        {
            BranchId = branch.Id,
            BranchName = branch.Name,
            Categories = categories
                .Select(c => new BranchMenuCategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Items = c.Items
                        .Where(i => i.Availability == MenuItemAvailability.Available)
                        .Select(i => new BranchMenuItemDto
                        {
                            Id = i.Id,
                            Name = i.Name,
                            Description = i.Description,
                            PhotoUrl = i.PhotoUrl,
                            Price = i.Price,
                            ModifierGroups = i.ModifierGroups.Select(g => new BranchMenuModifierGroupDto
                            {
                                Id = g.Id,
                                Name = g.Name,
                                SelectionType = g.SelectionType.ToString(),
                                MaxQuantity = g.MaxQuantity,
                                Modifiers = g.Modifiers
                                    .Where(m => m.IsAvailable)
                                    .Select(m => new BranchMenuModifierDto { Id = m.Id, Name = m.Name, PriceAdjustment = m.PriceAdjustment })
                                    .ToList(),
                            }).ToList(),
                        })
                        .ToList(),
                })
                .Where(c => c.Items.Count > 0)
                .ToList(),
        };
    }
}
