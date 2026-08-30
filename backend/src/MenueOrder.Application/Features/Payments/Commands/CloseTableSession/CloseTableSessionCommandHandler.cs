using System.Text.Json;
using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Payments.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Payments.Commands.CloseTableSession;

public class CloseTableSessionCommandHandler : IRequestHandler<CloseTableSessionCommand, ReceiptDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUser _currentUser;
    private readonly IRealtimeNotifier _notifier;

    public CloseTableSessionCommandHandler(IApplicationDbContext context, ICurrentUser currentUser, IRealtimeNotifier notifier)
    {
        _context = context;
        _currentUser = currentUser;
        _notifier = notifier;
    }

    public async Task<ReceiptDto> Handle(CloseTableSessionCommand request, CancellationToken cancellationToken)
    {
        var tableSession = await _context.TableSessions
            .Include(ts => ts.Table)
            .Include(ts => ts.CustomerSessions)
            .FirstOrDefaultAsync(ts => ts.Id == request.TableSessionId, cancellationToken)
            ?? throw new NotFoundException(nameof(TableSession), request.TableSessionId);

        if (!_currentUser.HasRole(Role.Owner)
            && !_currentUser.HasRoleForBranch(Role.Admin, tableSession.BranchId)
            && !_currentUser.HasRoleForBranch(Role.Captain, tableSession.BranchId))
        {
            throw new ForbiddenException("You can only close table sessions for branches you manage.");
        }

        if (tableSession.Status == TableSessionStatus.Closed)
        {
            throw new ConflictException("This table session is already closed.");
        }

        if (tableSession.Status != TableSessionStatus.BillRequested)
        {
            throw new ConflictException("Generate the check before closing this table.");
        }

        var check = await _context.Checks
            .Include(c => c.CustomerBreakdowns)
            .FirstOrDefaultAsync(c => c.TableSessionId == tableSession.Id, cancellationToken)
            ?? throw new ConflictException("No check found for this table session.");

        var payments = await _context.Payments
            .Include(p => p.CustomerSession)
            .Where(p => p.TableSessionId == tableSession.Id)
            .ToListAsync(cancellationToken);

        var confirmedTotal = payments.Where(p => p.IsConfirmed).Sum(p => p.Amount);
        if (confirmedTotal < check.GrandTotal)
        {
            throw new ConflictException($"Remaining balance of {check.GrandTotal - confirmedTotal:0.00} must be paid before closing.");
        }

        var items = await _context.OrderItems
            .Include(oi => oi.Modifiers)
            .Include(oi => oi.Order)
            .Where(oi => oi.Order.TableSessionId == tableSession.Id)
            .ToListAsync(cancellationToken);
        var billableItems = items.Where(i => TableAccountCalculator.IsBillable(i.Status)).ToList();

        var accountDto = TableAccountCalculator.FromCheck(tableSession, check, billableItems);
        var snapshot = new ReceiptSnapshot
        {
            Account = accountDto,
            Payments = payments.Select(PaymentResultMapper.ToPaymentDto).ToList(),
        };

        var receipt = new Receipt
        {
            TableSessionId = tableSession.Id,
            CheckId = check.Id,
            BranchId = tableSession.BranchId,
            TableNumber = tableSession.Table.TableNumber,
            GrandTotal = check.GrandTotal,
            SnapshotJson = JsonSerializer.Serialize(snapshot),
        };
        _context.Receipts.Add(receipt);

        var now = DateTime.UtcNow;
        tableSession.Status = TableSessionStatus.Closed;
        tableSession.ClosedAt = now;
        tableSession.LastActivityAt = now;
        if (tableSession.Table.Status == TableStatus.Occupied)
        {
            tableSession.Table.Status = TableStatus.Available;
        }

        _context.AuditLogEntries.Add(new AuditLogEntry
        {
            BranchId = tableSession.BranchId,
            TableId = tableSession.TableId,
            Action = "table_closed",
            ActorType = "Captain",
            ActorId = _currentUser.UserId,
            Success = true,
            Details = $"Grand total {check.GrandTotal:0.00} paid in full",
        });

        await _context.SaveChangesAsync(cancellationToken);

        await _notifier.NotifyBranchAsync(tableSession.BranchId, "TableClosed", new { tableSession.TableId, TableNumber = tableSession.Table.TableNumber }, cancellationToken);
        await _notifier.NotifyTableAsync(tableSession.TableId, "TableClosed", null, cancellationToken);

        return new ReceiptDto
        {
            Id = receipt.Id,
            TableSessionId = tableSession.Id,
            TableNumber = tableSession.Table.TableNumber,
            GrandTotal = receipt.GrandTotal,
            ClosedAt = receipt.ClosedAt,
        };
    }
}
