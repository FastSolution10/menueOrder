using MediatR;
using MenueOrder.Application.Features.Menu.DTOs;

namespace MenueOrder.Application.Features.Menu.Commands.ReorderMenuCategories;

public record ReorderMenuCategoriesCommand(Guid BranchId, List<Guid> OrderedCategoryIds) : IRequest<List<MenuCategoryDto>>;
