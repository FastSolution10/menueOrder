using FluentValidation;

namespace MenueOrder.Application.Features.Approvals.Commands.ApproveAllForTable;

public class ApproveAllForTableCommandValidator : AbstractValidator<ApproveAllForTableCommand>
{
    public ApproveAllForTableCommandValidator()
    {
        RuleFor(x => x.TableId).NotEmpty();
    }
}
