using MediatR;
using MenueOrder.Application.Features.Tables.DTOs;

namespace MenueOrder.Application.Features.Tables.Commands.RegenerateTableQr;

public record RegenerateTableQrCommand(Guid TableId) : IRequest<TableDto>;
