using FluentValidation;

namespace MenueOrder.Application.Features.Menu.Commands.ToggleMenuItemAvailability;

public class ToggleMenuItemAvailabilityCommandValidator : AbstractValidator<ToggleMenuItemAvailabilityCommand>
{
    public ToggleMenuItemAvailabilityCommandValidator()
    {
        RuleFor(x => x.ItemId).NotEmpty();
    }
}
