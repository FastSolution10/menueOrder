using MediatR;
using MenueOrder.Application.Features.Tables.DTOs;

namespace MenueOrder.Application.Features.Tables.Queries.GetTablesByBranch;

public record GetTablesByBranchQuery(Guid BranchId) : IRequest<List<TableDto>>;
