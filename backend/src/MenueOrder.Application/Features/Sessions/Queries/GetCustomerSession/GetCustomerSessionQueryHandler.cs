using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Sessions.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Sessions.Queries.GetCustomerSession;

public class GetCustomerSessionQueryHandler : IRequestHandler<GetCustomerSessionQuery, ScanResultDto>
{
    private readonly IApplicationDbContext _context;

    public GetCustomerSessionQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ScanResultDto> Handle(GetCustomerSessionQuery request, CancellationToken cancellationToken)
    {
        var customerSession = await _context.CustomerSessions
            .Include(cs => cs.TableSession).ThenInclude(ts => ts.Table).ThenInclude(t => t.Branch)
            .Include(cs => cs.TableSession).ThenInclude(ts => ts.CustomerSessions)
            .FirstOrDefaultAsync(cs => cs.SessionToken == request.SessionToken, cancellationToken)
            ?? throw new NotFoundException(nameof(CustomerSession), request.SessionToken);

        var now = DateTime.UtcNow;
        SessionExpiry.ExpireIfStale(customerSession.TableSession, now);

        if (customerSession.Status != CustomerSessionStatus.Active || customerSession.TableSession.Status != TableSessionStatus.Active)
        {
            await _context.SaveChangesAsync(cancellationToken);
            throw new ForbiddenException("This session has ended — please scan the table's QR code again.");
        }

        customerSession.LastActivityAt = now;
        customerSession.TableSession.LastActivityAt = now;
        await _context.SaveChangesAsync(cancellationToken);

        var table = customerSession.TableSession.Table;
        return ScanResultMapper.ToScanResultDto(customerSession, customerSession.TableSession, table, table.Branch);
    }
}
