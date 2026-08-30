using MediatR;
using MenueOrder.Application.Features.Menu.DTOs;

namespace MenueOrder.Application.Features.Menu.Queries.GetMenuCategoriesByBranch;

public record GetMenuCategoriesByBranchQuery(Guid BranchId) : IRequest<List<MenuCategoryDto>>;
