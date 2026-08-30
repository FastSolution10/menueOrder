using MediatR;
using MenueOrder.Application.Features.Orders.DTOs;

namespace MenueOrder.Application.Features.Approvals.Commands.RejectOrderItem;

public record RejectOrderItemCommand(Guid OrderItemId, string Reason) : IRequest<OrderItemDto>;
