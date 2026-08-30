using FluentValidation;

namespace MenueOrder.Application.Features.Payments.Commands.CloseTableSession;

public class CloseTableSessionCommandValidator : AbstractValidator<CloseTableSessionCommand>
{
    public CloseTableSessionCommandValidator()
    {
        RuleFor(x => x.TableSessionId).NotEmpty();
    }
}
