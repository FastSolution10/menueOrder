using FluentValidation;

namespace MenueOrder.Application.Features.TableAccounts.Commands.GenerateCheck;

public class GenerateCheckCommandValidator : AbstractValidator<GenerateCheckCommand>
{
    public GenerateCheckCommandValidator()
    {
        RuleFor(x => x.TableSessionId).NotEmpty();
        RuleFor(x => x.DiscountAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.DiscountLabel).MaximumLength(200);
    }
}
