using FluentValidation;

namespace MenueOrder.Application.Features.Payments.Commands.RequestCustomerPayment;

public class RequestCustomerPaymentCommandValidator : AbstractValidator<RequestCustomerPaymentCommand>
{
    public RequestCustomerPaymentCommandValidator()
    {
        RuleFor(x => x.CustomerSessionToken).NotEmpty();
        RuleFor(x => x.Method).IsInEnum();
    }
}
