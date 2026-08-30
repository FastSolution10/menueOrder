using MediatR;
using MenueOrder.Application.Features.Tables.DTOs;
using MenueOrder.Domain.Enums;

namespace MenueOrder.Application.Features.Tables.Commands.SetTableStatus;

public record SetTableStatusCommand(Guid TableId, TableStatus Status) : IRequest<TableDto>;
