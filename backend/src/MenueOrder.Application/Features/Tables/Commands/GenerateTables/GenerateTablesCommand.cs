using MediatR;
using MenueOrder.Application.Features.Tables.DTOs;

namespace MenueOrder.Application.Features.Tables.Commands.GenerateTables;

public record GenerateTablesCommand(Guid BranchId, int Count, int? StartingNumber) : IRequest<List<TableDto>>;
