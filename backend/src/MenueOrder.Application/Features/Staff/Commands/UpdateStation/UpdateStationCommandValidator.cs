using FluentValidation;

namespace MenueOrder.Application.Features.Staff.Commands.UpdateStation;

public class UpdateStationCommandValidator : AbstractValidator<UpdateStationCommand>
{
    public UpdateStationCommandValidator()
    {
        RuleFor(x => x.StationId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.OutputMode).IsInEnum();
    }
}
