using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Payments.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Payments.Commands.AddPayment;

public class AddPaymentCommandHandler : IRequestHandler<AddPaymentCommand, PaymentSummaryDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUser _currentUser;
    private readonly IRealtimeNotifier _notifier;

    public AddPaymentCommandHandler(IApplicationDbContext context, ICurrentUser currentUser, IRealtimeNotifier notifier)
    {
        _context = context;
        _currentUser = currentUser;
        _notifier = notifier;
    }

    public async Task<PaymentSummaryDto> Handle(AddPaymentCommand request, CancellationToken cancellationToken)
    {
        var tableSession = await _context.TableSessions
            .FirstOrDefaultAsync(ts => ts.Id == request.TableSessionId, cancellationToken)
            ?? throw new NotFoundException(nameof(TableSession), request.TableSessionId);

        if (!_currentUser.HasRole(Role.Owner)
            && !_currentUser.HasRoleForBranch(Role.Admin, tableSession.BranchId)
            && !_currentUser.HasRoleForBranch(Role.Captain, tableSession.BranchId))
        {
            throw new ForbiddenException("You can only record payments for branches you manage.");
        }

        if (tableSession.Status == TableSessionStatus.Closed)
        {
            throw new ConflictException("This table session is already closed.");
        }

        var check = await _context.Checks.FirstOrDefaultAsync(c => c.TableSessionId == tableSession.Id, cancellationToken)
            ?? throw new ConflictException("Generate the check before recording payments.");

        if (request.CustomerSessionId.HasValue)
        {
            var belongs = await _context.CustomerSessions.AnyAsync(
                cs => cs.Id == request.CustomerSessionId.Value && cs.TableSessionId == tableSession.Id, cancellationToken);
            if (!belongs)
            {
                throw new NotFoundException(nameof(CustomerSession), request.CustomerSessionId.Value);
            }
        }

        var payment = new Payment
        {
            TableSessionId = tableSession.Id,
            CheckId = check.Id,
            CustomerSessionId = request.CustomerSessionId,
            Amount = request.Amount,
            Method = request.Method,
            Reference = request.Reference,
            IsConfirmed = true,
            RecordedByStaffUserId = _currentUser.UserId,
        };
        _context.Payments.Add(payment);

        _context.AuditLogEntries.Add(new AuditLogEntry
        {
            BranchId = tableSession.BranchId,
            TableId = tableSession.TableId,
            Action = "payment_recorded",
            ActorType = "Captain",
            ActorId = _currentUser.UserId,
            Success = true,
            Details = $"{request.Amount:0.00} via {request.Method}",
        });

        await _context.SaveChangesAsync(cancellationToken);

        await _notifier.NotifyTableAsync(tableSession.TableId, "PaymentRecorded", new { request.Amount, request.Method }, cancellationToken);

        var allPayments = await _context.Payments.AsNoTracking()
            .Include(p => p.CustomerSession)
            .Where(p => p.TableSessionId == tableSession.Id)
            .ToListAsync(cancellationToken);

        return PaymentResultMapper.ToSummaryDto(tableSession.Id, check.GrandTotal, allPayments);
    }
}
