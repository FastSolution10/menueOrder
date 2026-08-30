using MediatR;
using MenueOrder.Application.Features.Orders.DTOs;

namespace MenueOrder.Application.Features.Orders.Queries.GetMyOrders;

public record GetMyOrdersQuery(string CustomerSessionToken) : IRequest<List<OrderDto>>;
