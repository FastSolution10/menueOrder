using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.TableAccounts.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.TableAccounts.Queries.GetMyCheck;

public class GetMyCheckQueryHandler : IRequestHandler<GetMyCheckQuery, MyCheckDto>
{
    private readonly IApplicationDbContext _context;

    public GetMyCheckQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<MyCheckDto> Handle(GetMyCheckQuery request, CancellationToken cancellationToken)
    {
        var customerSession = await _context.CustomerSessions.AsNoTracking()
            .Include(cs => cs.TableSession).ThenInclude(ts => ts.Table)
            .FirstOrDefaultAsync(cs => cs.SessionToken == request.CustomerSessionToken, cancellationToken)
            ?? throw new NotFoundException(nameof(CustomerSession), request.CustomerSessionToken);

        var check = await _context.Checks.AsNoTracking()
            .Include(c => c.CustomerBreakdowns)
            .FirstOrDefaultAsync(c => c.TableSessionId == customerSession.TableSessionId, cancellationToken)
            ?? throw new ConflictException("The check hasn't been requested for this table yet.");

        var myBreakdown = check.CustomerBreakdowns.FirstOrDefault(b => b.CustomerSessionId == customerSession.Id);

        var items = await _context.OrderItems.AsNoTracking()
            .Include(oi => oi.Modifiers)
            .Include(oi => oi.Order)
            .Where(oi => oi.Order.CustomerSessionId == customerSession.Id)
            .ToListAsync(cancellationToken);
        var billableItems = items.Where(i => TableAccountCalculator.IsBillable(i.Status)).ToList();

        return new MyCheckDto
        {
            TableNumber = customerSession.TableSession.Table.TableNumber,
            TableGrandTotal = check.GrandTotal,
            MyBreakdown = new TableAccountCustomerDto
            {
                CustomerSessionId = customerSession.Id,
                CustomerSessionLabel = customerSession.Label,
                Items = billableItems.Select(OrderResultMapper.ToOrderItemDto).ToList(),
                Subtotal = myBreakdown?.Subtotal ?? 0,
                DiscountShare = myBreakdown?.DiscountShare ?? 0,
                TaxShare = myBreakdown?.TaxShare ?? 0,
                ServiceChargeShare = myBreakdown?.ServiceChargeShare ?? 0,
                Total = myBreakdown?.Total ?? 0,
            },
        };
    }
}
