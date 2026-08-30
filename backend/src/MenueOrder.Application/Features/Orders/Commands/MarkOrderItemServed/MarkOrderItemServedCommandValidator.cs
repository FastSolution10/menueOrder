using FluentValidation;

namespace MenueOrder.Application.Features.Orders.Commands.MarkOrderItemServed;

public class MarkOrderItemServedCommandValidator : AbstractValidator<MarkOrderItemServedCommand>
{
    public MarkOrderItemServedCommandValidator()
    {
        RuleFor(x => x.OrderItemId).NotEmpty();
    }
}
