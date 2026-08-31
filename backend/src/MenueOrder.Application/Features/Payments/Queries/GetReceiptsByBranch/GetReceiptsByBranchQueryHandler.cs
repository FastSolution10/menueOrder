using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Payments.DTOs;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Payments.Queries.GetReceiptsByBranch;

public class GetReceiptsByBranchQueryHandler : IRequestHandler<GetReceiptsByBranchQuery, List<ReceiptDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUser _currentUser;

    public GetReceiptsByBranchQueryHandler(IApplicationDbContext context, ICurrentUser currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<List<ReceiptDto>> Handle(GetReceiptsByBranchQuery request, CancellationToken cancellationToken)
    {
        if (!_currentUser.HasRole(Role.Owner)
            && !_currentUser.HasRoleForBranch(Role.Admin, request.BranchId)
            && !_currentUser.HasRoleForBranch(Role.Captain, request.BranchId))
        {
            throw new ForbiddenException("You can only view table history for branches you manage.");
        }

        var query = _context.Receipts.AsNoTracking().Where(r => r.BranchId == request.BranchId);

        if (request.Date.HasValue)
        {
            var dayStart = request.Date.Value.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            var dayEnd = dayStart.AddDays(1);
            query = query.Where(r => r.ClosedAt >= dayStart && r.ClosedAt < dayEnd);
        }

        var receipts = await query.OrderByDescending(r => r.ClosedAt).ToListAsync(cancellationToken);

        return receipts.Select(r => new ReceiptDto
        {
            Id = r.Id,
            TableSessionId = r.TableSessionId,
            TableNumber = r.TableNumber,
            GrandTotal = r.GrandTotal,
            ClosedAt = r.ClosedAt,
        }).ToList();
    }
}
