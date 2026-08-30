using FluentValidation;

namespace MenueOrder.Application.Features.Tickets.Commands.MarkReady;

public class MarkReadyCommandValidator : AbstractValidator<MarkReadyCommand>
{
    public MarkReadyCommandValidator()
    {
        RuleFor(x => x.TicketId).NotEmpty();
    }
}
