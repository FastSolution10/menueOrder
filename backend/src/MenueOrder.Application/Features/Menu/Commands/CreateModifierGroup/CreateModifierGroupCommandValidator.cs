using FluentValidation;

namespace MenueOrder.Application.Features.Menu.Commands.CreateModifierGroup;

public class CreateModifierGroupCommandValidator : AbstractValidator<CreateModifierGroupCommand>
{
    public CreateModifierGroupCommandValidator()
    {
        RuleFor(x => x.BranchId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.SelectionType).IsInEnum();
        RuleFor(x => x.MaxQuantity).GreaterThanOrEqualTo(1);

        RuleForEach(x => x.Modifiers).ChildRules(modifier =>
        {
            modifier.RuleFor(m => m.Name).NotEmpty().MaximumLength(200);
        });
    }
}
