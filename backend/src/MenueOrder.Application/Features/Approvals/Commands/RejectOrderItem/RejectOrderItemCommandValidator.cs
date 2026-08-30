using FluentValidation;
using MenueOrder.Application.Common;

namespace MenueOrder.Application.Features.Approvals.Commands.RejectOrderItem;

public class RejectOrderItemCommandValidator : AbstractValidator<RejectOrderItemCommand>
{
    public RejectOrderItemCommandValidator()
    {
        RuleFor(x => x.OrderItemId).NotEmpty();
        RuleFor(x => x.Reason).Must(r => RejectionReasons.Allowed.Contains(r))
            .WithMessage($"Reason must be one of: {string.Join(", ", RejectionReasons.Allowed)}.");
    }
}
