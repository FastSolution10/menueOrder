using AutoMapper;
using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Menu.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Menu.Commands.UpdateModifierGroup;

public class UpdateModifierGroupCommandHandler : IRequestHandler<UpdateModifierGroupCommand, ModifierGroupDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUser _currentUser;
    private readonly IMapper _mapper;

    public UpdateModifierGroupCommandHandler(IApplicationDbContext context, ICurrentUser currentUser, IMapper mapper)
    {
        _context = context;
        _currentUser = currentUser;
        _mapper = mapper;
    }

    public async Task<ModifierGroupDto> Handle(UpdateModifierGroupCommand request, CancellationToken cancellationToken)
    {
        var group = await _context.ModifierGroups
            .Include(g => g.Modifiers)
            .FirstOrDefaultAsync(g => g.Id == request.GroupId, cancellationToken)
            ?? throw new NotFoundException(nameof(ModifierGroup), request.GroupId);

        if (!_currentUser.HasRole(Role.Owner) && !_currentUser.HasRoleForBranch(Role.Admin, group.BranchId))
        {
            throw new ForbiddenException("You can only manage the menu for branches you manage.");
        }

        group.Name = request.Name;
        group.SelectionType = request.SelectionType;
        group.MaxQuantity = request.MaxQuantity;

        var keptIds = request.Modifiers.Where(m => m.Id.HasValue).Select(m => m.Id!.Value).ToHashSet();
        var removed = group.Modifiers.Where(m => !keptIds.Contains(m.Id)).ToList();
        foreach (var modifier in removed)
        {
            group.Modifiers.Remove(modifier);
            _context.Modifiers.Remove(modifier);
        }

        foreach (var row in request.Modifiers)
        {
            var existing = row.Id.HasValue ? group.Modifiers.FirstOrDefault(m => m.Id == row.Id.Value) : null;
            if (existing is not null)
            {
                existing.Name = row.Name;
                existing.PriceAdjustment = row.PriceAdjustment;
                existing.IsAvailable = row.IsAvailable;
            }
            else
            {
                group.Modifiers.Add(new Modifier
                {
                    ModifierGroupId = group.Id,
                    Name = row.Name,
                    PriceAdjustment = row.PriceAdjustment,
                    IsAvailable = row.IsAvailable,
                });
            }
        }

        await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<ModifierGroupDto>(group);
    }
}
