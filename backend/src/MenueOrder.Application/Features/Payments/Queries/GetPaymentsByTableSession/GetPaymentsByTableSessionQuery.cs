using MediatR;
using MenueOrder.Application.Features.Payments.DTOs;

namespace MenueOrder.Application.Features.Payments.Queries.GetPaymentsByTableSession;

public record GetPaymentsByTableSessionQuery(Guid TableSessionId) : IRequest<PaymentSummaryDto>;
