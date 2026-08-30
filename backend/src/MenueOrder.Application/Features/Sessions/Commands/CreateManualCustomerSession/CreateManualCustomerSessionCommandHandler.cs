using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Sessions.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Sessions.Commands.CreateManualCustomerSession;

public class CreateManualCustomerSessionCommandHandler : IRequestHandler<CreateManualCustomerSessionCommand, ScanResultDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUser _currentUser;

    public CreateManualCustomerSessionCommandHandler(IApplicationDbContext context, ICurrentUser currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<ScanResultDto> Handle(CreateManualCustomerSessionCommand request, CancellationToken cancellationToken)
    {
        var table = await _context.Tables
            .Include(t => t.Branch)
            .FirstOrDefaultAsync(t => t.Id == request.TableId, cancellationToken)
            ?? throw new NotFoundException(nameof(Table), request.TableId);

        if (!_currentUser.HasRole(Role.Owner)
            && !_currentUser.HasRoleForBranch(Role.Admin, table.BranchId)
            && !_currentUser.HasRoleForBranch(Role.Captain, table.BranchId))
        {
            throw new ForbiddenException("You can only manage sessions for branches you manage.");
        }

        if (table.Status != TableStatus.Available && table.Status != TableStatus.Occupied)
        {
            throw new ForbiddenException("This table isn't currently accepting orders.");
        }

        var now = DateTime.UtcNow;
        var branch = table.Branch;

        var tableSession = await _context.TableSessions
            .Include(ts => ts.CustomerSessions)
            .FirstOrDefaultAsync(ts => ts.TableId == table.Id && ts.Status == TableSessionStatus.Active, cancellationToken);

        if (tableSession is null)
        {
            tableSession = new TableSession { TableId = table.Id, BranchId = branch.Id };
            _context.TableSessions.Add(tableSession);
            table.Status = TableStatus.Occupied;
        }

        var customerSession = new CustomerSession
        {
            TableSessionId = tableSession.Id,
            Label = CustomerSessionLabeler.Next(tableSession.CustomerSessions.Count),
            SessionToken = OpaqueTokenGenerator.Generate(),
            IsManual = true,
            CreatedByStaffUserId = _currentUser.UserId,
        };
        tableSession.CustomerSessions.Add(customerSession);
        tableSession.LastActivityAt = now;

        _context.AuditLogEntries.Add(new AuditLogEntry
        {
            BranchId = branch.Id,
            TableId = table.Id,
            Action = "manual_session_created",
            ActorType = "Captain",
            ActorId = _currentUser.UserId,
            Success = true,
        });

        await _context.SaveChangesAsync(cancellationToken);

        return ScanResultMapper.ToScanResultDto(customerSession, tableSession, table, branch);
    }
}
