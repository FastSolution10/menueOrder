using FluentValidation;

namespace MenueOrder.Application.Features.Orders.Commands.SubmitOrder;

public class SubmitOrderCommandValidator : AbstractValidator<SubmitOrderCommand>
{
    public SubmitOrderCommandValidator()
    {
        RuleFor(x => x.CustomerSessionToken).NotEmpty();
        RuleFor(x => x.Lines).NotEmpty();
    }
}
