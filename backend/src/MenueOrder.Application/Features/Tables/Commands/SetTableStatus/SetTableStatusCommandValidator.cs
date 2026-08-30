using FluentValidation;
using MenueOrder.Domain.Enums;

namespace MenueOrder.Application.Features.Tables.Commands.SetTableStatus;

public class SetTableStatusCommandValidator : AbstractValidator<SetTableStatusCommand>
{
    private static readonly TableStatus[] ManuallySettableStatuses =
    [
        TableStatus.Available,
        TableStatus.Maintenance,
        TableStatus.Closed,
    ];

    public SetTableStatusCommandValidator()
    {
        RuleFor(x => x.TableId).NotEmpty();
        RuleFor(x => x.Status)
            .Must(status => ManuallySettableStatuses.Contains(status))
            .WithMessage("Only Available, Maintenance, or Closed can be set manually — Occupied/Reserved are system-managed by table sessions.");
    }
}
