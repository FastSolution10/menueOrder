using MediatR;
using MenueOrder.Application.Features.Payments.DTOs;

namespace MenueOrder.Application.Features.Payments.Commands.ConfirmPayment;

public record ConfirmPaymentCommand(Guid PaymentId) : IRequest<PaymentSummaryDto>;
