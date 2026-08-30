using MediatR;
using MenueOrder.Application.Features.Approvals.DTOs;

namespace MenueOrder.Application.Features.Approvals.Queries.GetApprovalQueue;

/// <summary>Pending items across the branch, oldest first — optionally scoped to one table for the drill-in.</summary>
public record GetApprovalQueueQuery(Guid BranchId, Guid? TableId) : IRequest<List<ApprovalQueueItemDto>>;
