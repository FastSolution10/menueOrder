using MediatR;
using MenueOrder.Application.Features.Orders.DTOs;

namespace MenueOrder.Application.Features.Orders.Commands.CancelOrderItem;

public record CancelOrderItemCommand(Guid OrderItemId, string? Reason) : IRequest<OrderItemDto>;
