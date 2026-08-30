using MediatR;

namespace MenueOrder.Application.Features.Menu.Commands.DeleteMenuItem;

public record DeleteMenuItemCommand(Guid ItemId) : IRequest;
