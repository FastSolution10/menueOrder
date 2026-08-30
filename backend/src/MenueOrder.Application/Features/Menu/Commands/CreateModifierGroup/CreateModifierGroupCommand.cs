using MediatR;
using MenueOrder.Application.Features.Menu.DTOs;
using MenueOrder.Domain.Enums;

namespace MenueOrder.Application.Features.Menu.Commands.CreateModifierGroup;

public record CreateModifierGroupCommand(
    Guid BranchId,
    string Name,
    ModifierSelectionType SelectionType,
    int MaxQuantity,
    List<ModifierRowInput> Modifiers) : IRequest<ModifierGroupDto>;
