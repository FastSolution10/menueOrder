using MediatR;
using MenueOrder.Application.Features.Payments.DTOs;
using MenueOrder.Domain.Enums;

namespace MenueOrder.Application.Features.Payments.Commands.AddPayment;

/// <summary>Captain records a payment — full table amount or per-customer, confirmed immediately.</summary>
public record AddPaymentCommand(
    Guid TableSessionId,
    decimal Amount,
    PaymentMethod Method,
    string? Reference,
    Guid? CustomerSessionId) : IRequest<PaymentSummaryDto>;
