using FluentValidation;

namespace MenueOrder.Application.Features.Tickets.Commands.StartPreparing;

public class StartPreparingCommandValidator : AbstractValidator<StartPreparingCommand>
{
    public StartPreparingCommandValidator()
    {
        RuleFor(x => x.TicketId).NotEmpty();
    }
}
