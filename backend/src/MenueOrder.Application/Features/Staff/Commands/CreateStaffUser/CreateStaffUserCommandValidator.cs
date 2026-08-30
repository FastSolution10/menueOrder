using FluentValidation;
using MenueOrder.Domain.Enums;

namespace MenueOrder.Application.Features.Staff.Commands.CreateStaffUser;

public class CreateStaffUserCommandValidator : AbstractValidator<CreateStaffUserCommand>
{
    public CreateStaffUserCommandValidator()
    {
        RuleFor(x => x.RestaurantId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x)
            .Must(x => !string.IsNullOrWhiteSpace(x.Email) || !string.IsNullOrWhiteSpace(x.Phone))
            .WithMessage("Either an email or a phone number is required.");
        RuleFor(x => x.Role)
            .NotEqual(Role.Owner)
            .WithMessage("Owner accounts cannot be created from the staff user list.")
            .IsInEnum();

        RuleFor(x => x.BranchIds)
            .NotEmpty().WithMessage("At least one branch must be selected.")
            .Must(b => b.Count == 1)
            .When(x => x.Role is Role.Captain or Role.Kitchen)
            .WithMessage("Captain and Kitchen accounts are scoped to exactly one branch.");

        RuleFor(x => x.StationIds)
            .NotEmpty()
            .When(x => x.Role == Role.Kitchen)
            .WithMessage("Kitchen accounts require at least one station assignment.");

        RuleFor(x => x.StationIds)
            .Empty()
            .When(x => x.Role != Role.Kitchen)
            .WithMessage("Only Kitchen accounts can be assigned to stations.");
    }
}
