using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.TableAccounts.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.TableAccounts.Commands.GenerateCheck;

public class GenerateCheckCommandHandler : IRequestHandler<GenerateCheckCommand, TableAccountDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUser _currentUser;
    private readonly IRealtimeNotifier _notifier;

    public GenerateCheckCommandHandler(IApplicationDbContext context, ICurrentUser currentUser, IRealtimeNotifier notifier)
    {
        _context = context;
        _currentUser = currentUser;
        _notifier = notifier;
    }

    public async Task<TableAccountDto> Handle(GenerateCheckCommand request, CancellationToken cancellationToken)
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
            throw new ForbiddenException("You can only generate a check for branches you manage.");
        }

        if (tableSession.Status != TableSessionStatus.Active)
        {
            throw new ConflictException($"This table session is already {tableSession.Status} — a check can only be generated once, from Active.");
        }

        var alreadyHasCheck = await _context.Checks.AnyAsync(c => c.TableSessionId == tableSession.Id, cancellationToken);
        if (alreadyHasCheck)
        {
            throw new ConflictException("A check has already been generated for this table session.");
        }

        var branch = await _context.Branches.AsNoTracking().FirstOrDefaultAsync(b => b.Id == tableSession.BranchId, cancellationToken)
            ?? throw new NotFoundException(nameof(Branch), tableSession.BranchId);

        var items = await _context.OrderItems
            .Include(oi => oi.Modifiers)
            .Include(oi => oi.Order)
            .Where(oi => oi.Order.TableSessionId == tableSession.Id)
            .ToListAsync(cancellationToken);
        var billableItems = items.Where(i => TableAccountCalculator.IsBillable(i.Status)).ToList();

        var account = TableAccountCalculator.Calculate(
            tableSession,
            tableSession.CustomerSessions,
            billableItems,
            branch.TaxRatePercent,
            branch.ServiceChargePercent,
            request.DiscountAmount,
            request.DiscountLabel);

        var check = new Check
        {
            TableSessionId = tableSession.Id,
            BranchId = tableSession.BranchId,
            Subtotal = account.Subtotal,
            DiscountAmount = account.DiscountAmount,
            DiscountLabel = account.DiscountLabel,
            TaxAmount = account.TaxAmount,
            ServiceChargeAmount = account.ServiceChargeAmount,
            GrandTotal = account.GrandTotal,
            CustomerBreakdowns = account.Customers.Select(c => new CheckCustomerBreakdown
            {
                CustomerSessionId = c.CustomerSessionId,
                CustomerSessionLabel = c.CustomerSessionLabel,
                Subtotal = c.Subtotal,
                DiscountShare = c.DiscountShare,
                TaxShare = c.TaxShare,
                ServiceChargeShare = c.ServiceChargeShare,
                Total = c.Total,
            }).ToList(),
        };
        _context.Checks.Add(check);

        tableSession.Status = TableSessionStatus.BillRequested;
        tableSession.LastActivityAt = DateTime.UtcNow;

        _context.AuditLogEntries.Add(new AuditLogEntry
        {
            BranchId = tableSession.BranchId,
            TableId = tableSession.TableId,
            Action = "check_generated",
            ActorType = "Captain",
            ActorId = _currentUser.UserId,
            Success = true,
            Details = $"Grand total {account.GrandTotal:0.00}",
        });

        await _context.SaveChangesAsync(cancellationToken);

        await _notifier.NotifyTableAsync(tableSession.TableId, "CheckGenerated", new { CheckId = check.Id, account.GrandTotal }, cancellationToken);

        account.IsGenerated = true;
        account.CheckId = check.Id;
        account.GeneratedAt = check.GeneratedAt;
        return account;
    }
}
