using MediatR;
using MenueOrder.Application.Features.Sessions.DTOs;

namespace MenueOrder.Application.Features.Sessions.Queries.GetTableSessionsByBranch;

/// <summary>The Table Session Monitor list — active tables for a branch.</summary>
public record GetTableSessionsByBranchQuery(Guid BranchId) : IRequest<List<TableSessionSummaryDto>>;
