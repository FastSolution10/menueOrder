using FluentValidation;

namespace MenueOrder.Application.Features.Tables.Commands.GenerateTables;

public class GenerateTablesCommandValidator : AbstractValidator<GenerateTablesCommand>
{
    public GenerateTablesCommandValidator()
    {
        RuleFor(x => x.BranchId).NotEmpty();
        RuleFor(x => x.Count).InclusiveBetween(1, 200);
        RuleFor(x => x.StartingNumber).GreaterThanOrEqualTo(1).When(x => x.StartingNumber.HasValue);
    }
}
