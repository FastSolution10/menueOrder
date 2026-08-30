using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Payments.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Payments.Commands.RequestCustomerPayment;

public class RequestCustomerPaymentCommandHandler : IRequestHandler<RequestCustomerPaymentCommand, PaymentDto>
{
    private readonly IApplicationDbContext _context;

    public RequestCustomerPaymentCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PaymentDto> Handle(RequestCustomerPaymentCommand request, CancellationToken cancellationToken)
    {
        var customerSession = await _context.CustomerSessions
            .FirstOrDefaultAsync(cs => cs.SessionToken == request.CustomerSessionToken, cancellationToken)
            ?? throw new NotFoundException(nameof(CustomerSession), request.CustomerSessionToken);

        var check = await _context.Checks
            .Include(c => c.CustomerBreakdowns)
            .FirstOrDefaultAsync(c => c.TableSessionId == customerSession.TableSessionId, cancellationToken)
            ?? throw new ConflictException("The check hasn't been requested for this table yet.");

        var myBreakdown = check.CustomerBreakdowns.FirstOrDefault(b => b.CustomerSessionId == customerSession.Id)
            ?? throw new ConflictException("No billable items found for this session.");

        var payment = new Payment
        {
            TableSessionId = check.TableSessionId,
            CheckId = check.Id,
            CustomerSessionId = customerSession.Id,
            Amount = myBreakdown.Total,
            Method = request.Method,
            IsConfirmed = false,
        };
        _context.Payments.Add(payment);

        _context.AuditLogEntries.Add(new AuditLogEntry
        {
            BranchId = check.BranchId,
            Action = "customer_payment_claimed",
            ActorType = "Client",
            Success = true,
            Details = $"{payment.Amount:0.00} via {request.Method} — awaiting staff confirmation",
        });

        await _context.SaveChangesAsync(cancellationToken);

        return PaymentResultMapper.ToPaymentDto(payment);
    }
}
