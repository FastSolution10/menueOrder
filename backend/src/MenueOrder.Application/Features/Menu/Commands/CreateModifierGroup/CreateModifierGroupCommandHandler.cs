using AutoMapper;
using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Menu.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Menu.Commands.CreateModifierGroup;

public class CreateModifierGroupCommandHandler : IRequestHandler<CreateModifierGroupCommand, ModifierGroupDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUser _currentUser;
    private readonly IMapper _mapper;

    public CreateModifierGroupCommandHandler(IApplicationDbContext context, ICurrentUser currentUser, IMapper mapper)
    {
        _context = context;
        _currentUser = currentUser;
        _mapper = mapper;
    }

    public async Task<ModifierGroupDto> Handle(CreateModifierGroupCommand request, CancellationToken cancellationToken)
    {
        var branch = await _context.Branches.FirstOrDefaultAsync(b => b.Id == request.BranchId, cancellationToken)
            ?? throw new NotFoundException(nameof(Branch), request.BranchId);

        if (!_currentUser.HasRole(Role.Owner) && !_currentUser.HasRoleForBranch(Role.Admin, branch.Id))
        {
            throw new ForbiddenException("You can only manage the menu for branches you manage.");
        }

        var group = new ModifierGroup
        {
            BranchId = branch.Id,
            Name = request.Name,
            SelectionType = request.SelectionType,
            MaxQuantity = request.MaxQuantity,
            Modifiers = request.Modifiers.Select(m => new Modifier
            {
                Name = m.Name,
                PriceAdjustment = m.PriceAdjustment,
                IsAvailable = m.IsAvailable,
            }).ToList(),
        };

        _context.ModifierGroups.Add(group);
        await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<ModifierGroupDto>(group);
    }
}
