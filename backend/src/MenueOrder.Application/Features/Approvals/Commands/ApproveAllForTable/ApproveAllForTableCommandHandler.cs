using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Orders.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Approvals.Commands.ApproveAllForTable;

public class ApproveAllForTableCommandHandler : IRequestHandler<ApproveAllForTableCommand, List<OrderItemDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUser _currentUser;
    private readonly IRealtimeNotifier _notifier;

    public ApproveAllForTableCommandHandler(IApplicationDbContext context, ICurrentUser currentUser, IRealtimeNotifier notifier)
    {
        _context = context;
        _currentUser = currentUser;
        _notifier = notifier;
    }

    public async Task<List<OrderItemDto>> Handle(ApproveAllForTableCommand request, CancellationToken cancellationToken)
    {
        var table = await _context.Tables.FirstOrDefaultAsync(t => t.Id == request.TableId, cancellationToken)
            ?? throw new NotFoundException(nameof(Table), request.TableId);

        if (!_currentUser.HasRole(Role.Owner)
            && !_currentUser.HasRoleForBranch(Role.Admin, table.BranchId)
            && !_currentUser.HasRoleForBranch(Role.Captain, table.BranchId))
        {
            throw new ForbiddenException("You can only approve items for branches you manage.");
        }

        var items = await _context.OrderItems
            .Include(oi => oi.MenuItem)
            .Include(oi => oi.Modifiers)
            .Include(oi => oi.Order).ThenInclude(o => o.TableSession)
            .Where(oi => oi.Status == OrderItemStatus.PendingApproval && oi.Order.TableSession.TableId == request.TableId)
            .ToListAsync(cancellationToken);

        foreach (var item in items)
        {
            OrderApprovalHelper.Approve(_context, item, _currentUser.UserId);
        }

        TicketBuilder.CreateTicketsForBatch(_context, items, table.BranchId, table.Id);
        await _context.SaveChangesAsync(cancellationToken);

        var stationIds = items.Where(i => i.StationId.HasValue).Select(i => i.StationId!.Value).Distinct().ToList();
        var stations = await _context.Stations.AsNoTracking().Where(s => stationIds.Contains(s.Id)).ToDictionaryAsync(s => s.Id, cancellationToken);
        foreach (var item in items.Where(i => i.StationId.HasValue))
        {
            item.Station = stations.GetValueOrDefault(item.StationId!.Value);
        }

        if (items.Count > 0)
        {
            await _notifier.NotifyTableAsync(request.TableId, "ItemApproved", new { Count = items.Count }, cancellationToken);
        }
        foreach (var stationId in stationIds)
        {
            await _notifier.NotifyStationAsync(stationId, "TicketCreated", null, cancellationToken);
        }

        return items.Select(OrderResultMapper.ToOrderItemDto).ToList();
    }
}
