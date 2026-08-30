using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.TableAccounts.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.TableAccounts.Queries.GetTableAccount;

public class GetTableAccountQueryHandler : IRequestHandler<GetTableAccountQuery, TableAccountDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUser _currentUser;

    public GetTableAccountQueryHandler(IApplicationDbContext context, ICurrentUser currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<TableAccountDto> Handle(GetTableAccountQuery request, CancellationToken cancellationToken)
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
            throw new ForbiddenException("You can only view the table account for branches you manage.");
        }

        var items = await _context.OrderItems
            .Include(oi => oi.Modifiers)
            .Include(oi => oi.Order)
            .Where(oi => oi.Order.TableSessionId == tableSession.Id)
            .ToListAsync(cancellationToken);
        var billableItems = items.Where(i => TableAccountCalculator.IsBillable(i.Status)).ToList();

        var existingCheck = await _context.Checks.AsNoTracking()
            .Include(c => c.CustomerBreakdowns)
            .FirstOrDefaultAsync(c => c.TableSessionId == tableSession.Id, cancellationToken);

        if (existingCheck is not null)
        {
            var itemsByCustomer = billableItems.ToLookup(i => i.Order.CustomerSessionId);
            return new TableAccountDto
            {
                TableSessionId = tableSession.Id,
                TableId = tableSession.TableId,
                TableNumber = tableSession.Table.TableNumber,
                GuestCount = tableSession.CustomerSessions.Count,
                StartedAt = tableSession.StartedAt,
                Customers = existingCheck.CustomerBreakdowns.Select(b => new TableAccountCustomerDto
                {
                    CustomerSessionId = b.CustomerSessionId,
                    CustomerSessionLabel = b.CustomerSessionLabel,
                    Items = itemsByCustomer[b.CustomerSessionId].Select(OrderResultMapper.ToOrderItemDto).ToList(),
                    Subtotal = b.Subtotal,
                    DiscountShare = b.DiscountShare,
                    TaxShare = b.TaxShare,
                    ServiceChargeShare = b.ServiceChargeShare,
                    Total = b.Total,
                }).ToList(),
                Subtotal = existingCheck.Subtotal,
                DiscountAmount = existingCheck.DiscountAmount,
                DiscountLabel = existingCheck.DiscountLabel,
                TaxAmount = existingCheck.TaxAmount,
                ServiceChargeAmount = existingCheck.ServiceChargeAmount,
                GrandTotal = existingCheck.GrandTotal,
                IsGenerated = true,
                CheckId = existingCheck.Id,
                GeneratedAt = existingCheck.GeneratedAt,
            };
        }

        var branch = await _context.Branches.AsNoTracking().FirstOrDefaultAsync(b => b.Id == tableSession.BranchId, cancellationToken)
            ?? throw new NotFoundException(nameof(Branch), tableSession.BranchId);

        return TableAccountCalculator.Calculate(
            tableSession,
            tableSession.CustomerSessions,
            billableItems,
            branch.TaxRatePercent,
            branch.ServiceChargePercent,
            request.PreviewDiscountAmount ?? 0,
            request.PreviewDiscountLabel);
    }
}
