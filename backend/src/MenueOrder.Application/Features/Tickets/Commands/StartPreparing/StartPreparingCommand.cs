using MediatR;
using MenueOrder.Application.Features.Tickets.DTOs;

namespace MenueOrder.Application.Features.Tickets.Commands.StartPreparing;

public record StartPreparingCommand(Guid TicketId) : IRequest<TicketDto>;
