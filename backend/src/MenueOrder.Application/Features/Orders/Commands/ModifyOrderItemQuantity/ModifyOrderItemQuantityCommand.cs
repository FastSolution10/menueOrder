using MediatR;
using MenueOrder.Application.Features.Orders.DTOs;

namespace MenueOrder.Application.Features.Orders.Commands.ModifyOrderItemQuantity;

public record ModifyOrderItemQuantityCommand(Guid OrderItemId, int NewQuantity) : IRequest<OrderItemDto>;
