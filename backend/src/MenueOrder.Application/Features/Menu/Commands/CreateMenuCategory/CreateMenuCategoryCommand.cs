using MediatR;
using MenueOrder.Application.Features.Menu.DTOs;

namespace MenueOrder.Application.Features.Menu.Commands.CreateMenuCategory;

public record CreateMenuCategoryCommand(Guid BranchId, string Name) : IRequest<MenuCategoryDto>;
