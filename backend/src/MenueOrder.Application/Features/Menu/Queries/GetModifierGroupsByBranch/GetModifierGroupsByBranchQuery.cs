using MediatR;
using MenueOrder.Application.Features.Menu.DTOs;

namespace MenueOrder.Application.Features.Menu.Queries.GetModifierGroupsByBranch;

public record GetModifierGroupsByBranchQuery(Guid BranchId) : IRequest<List<ModifierGroupDto>>;
