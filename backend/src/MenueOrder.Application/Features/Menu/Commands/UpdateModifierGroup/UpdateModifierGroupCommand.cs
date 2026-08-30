using MediatR;
using MenueOrder.Application.Features.Menu.DTOs;
using MenueOrder.Domain.Enums;

namespace MenueOrder.Application.Features.Menu.Commands.UpdateModifierGroup;

public record UpdateModifierGroupCommand(
    Guid GroupId,
    string Name,
    ModifierSelectionType SelectionType,
    int MaxQuantity,
    List<ModifierRowInput> Modifiers) : IRequest<ModifierGroupDto>;
