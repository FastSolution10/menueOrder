using MediatR;
using MenueOrder.Application.Features.Payments.DTOs;

namespace MenueOrder.Application.Features.Payments.Queries.GetReceiptDetail;

public record GetReceiptDetailQuery(Guid ReceiptId) : IRequest<ReceiptDetailDto>;
