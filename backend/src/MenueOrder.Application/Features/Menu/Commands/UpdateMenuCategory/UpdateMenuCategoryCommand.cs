using MediatR;
using MenueOrder.Application.Features.Menu.DTOs;

namespace MenueOrder.Application.Features.Menu.Commands.UpdateMenuCategory;

public record UpdateMenuCategoryCommand(Guid CategoryId, string Name) : IRequest<MenuCategoryDto>;
