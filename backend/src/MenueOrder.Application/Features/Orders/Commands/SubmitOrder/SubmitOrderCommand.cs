using MediatR;
using MenueOrder.Application.Features.Orders.DTOs;

namespace MenueOrder.Application.Features.Orders.Commands.SubmitOrder;

/// <summary>The customer-facing "Submit Order" — identity proven by possession of the session token.
/// Latitude/Longitude re-run the geofence check as defense-in-depth against a shared session link.</summary>
public record SubmitOrderCommand(string CustomerSessionToken, List<CartLineInput> Lines, decimal? Latitude, decimal? Longitude) : IRequest<OrderDto>;
