using MediatR;
using MenueOrder.Application.Features.Orders.DTOs;

namespace MenueOrder.Application.Features.Orders.Commands.SubmitOrder;

/// <summary>The customer-facing "Submit Order" — identity proven by possession of the session token.</summary>
public record SubmitOrderCommand(string CustomerSessionToken, List<CartLineInput> Lines) : IRequest<OrderDto>;
