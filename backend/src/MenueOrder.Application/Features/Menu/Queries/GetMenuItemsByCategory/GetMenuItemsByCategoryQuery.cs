using MediatR;
using MenueOrder.Application.Features.Menu.DTOs;

namespace MenueOrder.Application.Features.Menu.Queries.GetMenuItemsByCategory;

public record GetMenuItemsByCategoryQuery(Guid CategoryId) : IRequest<List<MenuItemDto>>;
