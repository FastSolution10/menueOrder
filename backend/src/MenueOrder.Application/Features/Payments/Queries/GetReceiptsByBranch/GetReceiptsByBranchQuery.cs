using MediatR;
using MenueOrder.Application.Features.Payments.DTOs;

namespace MenueOrder.Application.Features.Payments.Queries.GetReceiptsByBranch;

/// <summary>Table History — every closed table session's receipt for a branch, newest first.
/// Pass Date to scope to one calendar day (UTC); omit for all history.</summary>
public record GetReceiptsByBranchQuery(Guid BranchId, DateOnly? Date) : IRequest<List<ReceiptDto>>;
