using MediatR;
using MenueOrder.Application.Features.Tables.DTOs;

namespace MenueOrder.Application.Features.Tables.Commands.CreateTable;

public record CreateTableCommand(Guid BranchId, int? TableNumber) : IRequest<TableDto>;
