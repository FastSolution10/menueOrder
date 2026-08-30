using FluentValidation;

namespace MenueOrder.Application.Features.Branches.Commands.UpdateBranchStatus;

public class UpdateBranchStatusCommandValidator : AbstractValidator<UpdateBranchStatusCommand>
{
    public UpdateBranchStatusCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Status).IsInEnum();
    }
}
