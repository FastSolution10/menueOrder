using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Payments.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Payments.Commands.ConfirmPayment;

public class ConfirmPaymentCommandHandler : IRequestHandler<ConfirmPaymentCommand, PaymentSummaryDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUser _currentUser;

    public ConfirmPaymentCommandHandler(IApplicationDbContext context, ICurrentUser currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<PaymentSummaryDto> Handle(ConfirmPaymentCommand request, CancellationToken cancellationToken)
    {
        var payment = await _context.Payments
            .Include(p => p.TableSession)
            .Include(p => p.Check)
            .FirstOrDefaultAsync(p => p.Id == request.PaymentId, cancellationToken)
            ?? throw new NotFoundException(nameof(Payment), request.PaymentId);

        if (!_currentUser.HasRole(Role.Owner)
            && !_currentUser.HasRoleForBranch(Role.Admin, payment.TableSession.BranchId)
            && !_currentUser.HasRoleForBranch(Role.Captain, payment.TableSession.BranchId))
        {
            throw new ForbiddenException("You can only confirm payments for branches you manage.");
        }

        if (payment.IsConfirmed)
        {
            throw new ConflictException("This payment is already confirmed.");
        }

        payment.IsConfirmed = true;
        payment.RecordedByStaffUserId = _currentUser.UserId;

        _context.AuditLogEntries.Add(new AuditLogEntry
        {
            BranchId = payment.TableSession.BranchId,
            TableId = payment.TableSession.TableId,
            Action = "payment_confirmed",
            ActorType = "Captain",
            ActorId = _currentUser.UserId,
            Success = true,
            Details = $"{payment.Amount:0.00} via {payment.Method}",
        });

        await _context.SaveChangesAsync(cancellationToken);

        var allPayments = await _context.Payments.AsNoTracking()
            .Include(p => p.CustomerSession)
            .Where(p => p.TableSessionId == payment.TableSessionId)
            .ToListAsync(cancellationToken);

        return PaymentResultMapper.ToSummaryDto(payment.TableSessionId, payment.Check.GrandTotal, allPayments);
    }
}
