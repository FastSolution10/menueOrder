using MediatR;
using MenueOrder.Application.Features.Tickets.DTOs;

namespace MenueOrder.Application.Features.Tickets.Commands.MarkReady;

public record MarkReadyCommand(Guid TicketId) : IRequest<TicketDto>;
