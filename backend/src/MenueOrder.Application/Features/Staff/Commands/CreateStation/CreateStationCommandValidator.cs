using FluentValidation;

namespace MenueOrder.Application.Features.Staff.Commands.CreateStation;

public class CreateStationCommandValidator : AbstractValidator<CreateStationCommand>
{
    public CreateStationCommandValidator()
    {
        RuleFor(x => x.BranchId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.OutputMode).IsInEnum();
    }
}
