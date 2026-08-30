using FluentValidation;

namespace MenueOrder.Application.Features.Orders.Commands.CancelOrderItem;

public class CancelOrderItemCommandValidator : AbstractValidator<CancelOrderItemCommand>
{
    public CancelOrderItemCommandValidator()
    {
        RuleFor(x => x.OrderItemId).NotEmpty();
        RuleFor(x => x.Reason).MaximumLength(200);
    }
}
