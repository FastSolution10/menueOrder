using FluentValidation;

namespace MenueOrder.Application.Features.Approvals.Commands.ApproveOrderItem;

public class ApproveOrderItemCommandValidator : AbstractValidator<ApproveOrderItemCommand>
{
    public ApproveOrderItemCommandValidator()
    {
        RuleFor(x => x.OrderItemId).NotEmpty();
    }
}
