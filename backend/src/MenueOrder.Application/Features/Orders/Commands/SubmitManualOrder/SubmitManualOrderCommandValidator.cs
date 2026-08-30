using FluentValidation;

namespace MenueOrder.Application.Features.Orders.Commands.SubmitManualOrder;

public class SubmitManualOrderCommandValidator : AbstractValidator<SubmitManualOrderCommand>
{
    public SubmitManualOrderCommandValidator()
    {
        RuleFor(x => x.CustomerSessionId).NotEmpty();
        RuleFor(x => x.Lines).NotEmpty();
    }
}
