using MediatR;
using MenueOrder.Application.Features.Orders.DTOs;

namespace MenueOrder.Application.Features.Orders.Commands.MarkOrderItemServed;

/// <summary>Captain/waiter marks an item delivered to the table — a step Kitchen's Ready status never triggers itself.</summary>
public record MarkOrderItemServedCommand(Guid OrderItemId) : IRequest<OrderItemDto>;
