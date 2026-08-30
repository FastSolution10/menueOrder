using FluentValidation;

namespace MenueOrder.Application.Features.Tables.Commands.RegenerateTableQr;

public class RegenerateTableQrCommandValidator : AbstractValidator<RegenerateTableQrCommand>
{
    public RegenerateTableQrCommandValidator()
    {
        RuleFor(x => x.TableId).NotEmpty();
    }
}
