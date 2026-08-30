using MediatR;
using MenueOrder.Application.Features.Payments.DTOs;

namespace MenueOrder.Application.Features.Payments.Commands.CloseTableSession;

/// <summary>Closes the table once fully paid — writes the immutable receipt snapshot and frees the table.</summary>
public record CloseTableSessionCommand(Guid TableSessionId) : IRequest<ReceiptDto>;
