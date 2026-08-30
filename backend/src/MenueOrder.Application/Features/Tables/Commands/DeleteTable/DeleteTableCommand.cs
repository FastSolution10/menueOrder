using MediatR;

namespace MenueOrder.Application.Features.Tables.Commands.DeleteTable;

public record DeleteTableCommand(Guid TableId) : IRequest;
