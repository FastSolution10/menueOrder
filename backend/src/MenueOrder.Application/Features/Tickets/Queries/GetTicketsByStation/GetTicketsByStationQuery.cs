using MediatR;
using MenueOrder.Application.Features.Tickets.DTOs;

namespace MenueOrder.Application.Features.Tickets.Queries.GetTicketsByStation;

public record GetTicketsByStationQuery(Guid StationId) : IRequest<List<TicketDto>>;
