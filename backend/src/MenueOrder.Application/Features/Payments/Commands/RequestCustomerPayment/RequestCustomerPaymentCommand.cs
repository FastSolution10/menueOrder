using MediatR;
using MenueOrder.Application.Features.Payments.DTOs;
using MenueOrder.Domain.Enums;

namespace MenueOrder.Application.Features.Payments.Commands.RequestCustomerPayment;

/// <summary>Customer's "I've Paid" — amount is always their own check breakdown total, never client-supplied.</summary>
public record RequestCustomerPaymentCommand(string CustomerSessionToken, PaymentMethod Method) : IRequest<PaymentDto>;
