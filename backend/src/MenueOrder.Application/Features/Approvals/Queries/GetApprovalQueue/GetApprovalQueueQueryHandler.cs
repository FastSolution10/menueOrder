using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Approvals.DTOs;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Approvals.Queries.GetApprovalQueue;

public class GetApprovalQueueQueryHandler : IRequestHandler<GetApprovalQueueQuery, List<ApprovalQueueItemDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUser _currentUser;

    public GetApprovalQueueQueryHandler(IApplicationDbContext context, ICurrentUser currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<List<ApprovalQueueItemDto>> Handle(GetApprovalQueueQuery request, CancellationToken cancellationToken)
    {
        if (!_currentUser.HasRole(Role.Owner)
            && !_currentUser.HasRoleForBranch(Role.Admin, request.BranchId)
            && !_currentUser.HasRoleForBranch(Role.Captain, request.BranchId))
        {
            throw new ForbiddenException("You can only view the approval queue for branches you manage.");
        }

        var query = _context.OrderItems.AsNoTracking()
            .Include(oi => oi.Modifiers)
            .Include(oi => oi.Order).ThenInclude(o => o.CustomerSession)
            .Include(oi => oi.Order).ThenInclude(o => o.TableSession).ThenInclude(ts => ts.Table)
            .Where(oi => oi.Status == OrderItemStatus.PendingApproval && oi.Order.BranchId == request.BranchId);

        if (request.TableId.HasValue)
        {
            query = query.Where(oi => oi.Order.TableSession.TableId == request.TableId.Value);
        }

        var items = await query
            .OrderBy(oi => oi.Order.SubmittedAt)
            .ToListAsync(cancellationToken);

        return items.Select(oi => new ApprovalQueueItemDto
        {
            OrderItemId = oi.Id,
            OrderId = oi.OrderId,
            CustomerSessionId = oi.Order.CustomerSessionId,
            CustomerSessionLabel = oi.Order.CustomerSession.Label,
            TableId = oi.Order.TableSession.TableId,
            TableNumber = oi.Order.TableSession.Table.TableNumber,
            ItemName = oi.ItemNameSnapshot,
            Quantity = oi.Quantity,
            ModifierNames = oi.Modifiers.Select(m => m.NameSnapshot).ToList(),
            SubmittedAt = oi.Order.SubmittedAt,
        }).ToList();
    }
}
