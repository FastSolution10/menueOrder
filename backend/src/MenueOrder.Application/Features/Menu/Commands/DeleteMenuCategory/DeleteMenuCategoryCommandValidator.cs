using FluentValidation;

namespace MenueOrder.Application.Features.Menu.Commands.DeleteMenuCategory;

public class DeleteMenuCategoryCommandValidator : AbstractValidator<DeleteMenuCategoryCommand>
{
    public DeleteMenuCategoryCommandValidator()
    {
        RuleFor(x => x.CategoryId).NotEmpty();
    }
}
