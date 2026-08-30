using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Payments.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Payments.Queries.GetPaymentsByTableSession;

public class GetPaymentsByTableSessionQueryHandler : IRequestHandler<GetPaymentsByTableSessionQuery, PaymentSummaryDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUser _currentUser;

    public GetPaymentsByTableSessionQueryHandler(IApplicationDbContext context, ICurrentUser currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<PaymentSummaryDto> Handle(GetPaymentsByTableSessionQuery request, CancellationToken cancellationToken)
    {
        var tableSession = await _context.TableSessions.AsNoTracking()
            .FirstOrDefaultAsync(ts => ts.Id == request.TableSessionId, cancellationToken)
            ?? throw new NotFoundException(nameof(TableSession), request.TableSessionId);

        if (!_currentUser.HasRole(Role.Owner)
            && !_currentUser.HasRoleForBranch(Role.Admin, tableSession.BranchId)
            && !_currentUser.HasRoleForBranch(Role.Captain, tableSession.BranchId))
        {
            throw new ForbiddenException("You can only view payments for branches you manage.");
        }

        var check = await _context.Checks.AsNoTracking().FirstOrDefaultAsync(c => c.TableSessionId == tableSession.Id, cancellationToken);
        var grandTotal = check?.GrandTotal ?? 0;

        var payments = await _context.Payments.AsNoTracking()
            .Include(p => p.CustomerSession)
            .Where(p => p.TableSessionId == tableSession.Id)
            .ToListAsync(cancellationToken);

        return PaymentResultMapper.ToSummaryDto(tableSession.Id, grandTotal, payments);
    }
}
