using FluentValidation;

namespace MenueOrder.Application.Features.Tables.Commands.DeleteTable;

public class DeleteTableCommandValidator : AbstractValidator<DeleteTableCommand>
{
    public DeleteTableCommandValidator()
    {
        RuleFor(x => x.TableId).NotEmpty();
    }
}
