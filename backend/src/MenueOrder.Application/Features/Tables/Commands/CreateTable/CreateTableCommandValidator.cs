using FluentValidation;

namespace MenueOrder.Application.Features.Tables.Commands.CreateTable;

public class CreateTableCommandValidator : AbstractValidator<CreateTableCommand>
{
    public CreateTableCommandValidator()
    {
        RuleFor(x => x.BranchId).NotEmpty();
        RuleFor(x => x.TableNumber).GreaterThanOrEqualTo(1).When(x => x.TableNumber.HasValue);
    }
}
