using MediatR;
using MenueOrder.Application.Features.Orders.DTOs;

namespace MenueOrder.Application.Features.Orders.Commands.SubmitManualOrder;

/// <summary>Captain places an order on a customer's behalf (Manual Ordering fallback).</summary>
public record SubmitManualOrderCommand(Guid CustomerSessionId, List<CartLineInput> Lines) : IRequest<OrderDto>;
