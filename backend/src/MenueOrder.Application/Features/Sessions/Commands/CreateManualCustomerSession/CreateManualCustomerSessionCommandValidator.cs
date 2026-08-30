using FluentValidation;

namespace MenueOrder.Application.Features.Sessions.Commands.CreateManualCustomerSession;

public class CreateManualCustomerSessionCommandValidator : AbstractValidator<CreateManualCustomerSessionCommand>
{
    public CreateManualCustomerSessionCommandValidator()
    {
        RuleFor(x => x.TableId).NotEmpty();
    }
}
