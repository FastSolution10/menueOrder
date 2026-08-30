using MediatR;

namespace MenueOrder.Application.Features.Menu.Commands.DeleteMenuCategory;

public record DeleteMenuCategoryCommand(Guid CategoryId) : IRequest;
