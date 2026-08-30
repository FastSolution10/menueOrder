using FluentValidation;

namespace MenueOrder.Application.Features.Menu.Commands.ReorderMenuCategories;

public class ReorderMenuCategoriesCommandValidator : AbstractValidator<ReorderMenuCategoriesCommand>
{
    public ReorderMenuCategoriesCommandValidator()
    {
        RuleFor(x => x.BranchId).NotEmpty();
        RuleFor(x => x.OrderedCategoryIds).NotEmpty();
    }
}
