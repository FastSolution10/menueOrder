using MediatR;
using MenueOrder.Application.Features.Orders.DTOs;

namespace MenueOrder.Application.Features.Approvals.Commands.ApproveOrderItem;

public record ApproveOrderItemCommand(Guid OrderItemId) : IRequest<OrderItemDto>;
