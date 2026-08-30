using FluentValidation;

namespace MenueOrder.Application.Features.Menu.Commands.DeleteMenuItem;

public class DeleteMenuItemCommandValidator : AbstractValidator<DeleteMenuItemCommand>
{
    public DeleteMenuItemCommandValidator()
    {
        RuleFor(x => x.ItemId).NotEmpty();
    }
}
