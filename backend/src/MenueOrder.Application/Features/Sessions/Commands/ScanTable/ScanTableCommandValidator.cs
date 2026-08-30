using FluentValidation;

namespace MenueOrder.Application.Features.Sessions.Commands.ScanTable;

public class ScanTableCommandValidator : AbstractValidator<ScanTableCommand>
{
    public ScanTableCommandValidator()
    {
        RuleFor(x => x.QrToken).NotEmpty();
    }
}
