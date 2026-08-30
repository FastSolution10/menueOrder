using FluentValidation;

namespace MenueOrder.Application.Features.Orders.Commands.ModifyOrderItemQuantity;

public class ModifyOrderItemQuantityCommandValidator : AbstractValidator<ModifyOrderItemQuantityCommand>
{
    public ModifyOrderItemQuantityCommandValidator()
    {
        RuleFor(x => x.OrderItemId).NotEmpty();
        RuleFor(x => x.NewQuantity).GreaterThanOrEqualTo(1)
            .WithMessage("Quantity must be at least 1 — cancel the item instead of setting it to 0.");
    }
}
