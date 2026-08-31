using MediatR;
using MenueOrder.Application.Common;
using MenueOrder.Application.Features.Sessions.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;
using MenueOrder.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Features.Sessions.Commands.ScanTable;

public class ScanTableCommandHandler : IRequestHandler<ScanTableCommand, ScanResultDto>
{
    private readonly IApplicationDbContext _context;

    public ScanTableCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ScanResultDto> Handle(ScanTableCommand request, CancellationToken cancellationToken)
    {
        var table = await _context.Tables
            .Include(t => t.Branch)
            .FirstOrDefaultAsync(t => t.QrToken == request.QrToken, cancellationToken);

        if (table is null)
        {
            _context.AuditLogEntries.Add(new AuditLogEntry { Action = "invalid_token", ActorType = "Client", Success = false });
            await _context.SaveChangesAsync(cancellationToken);
            throw new ForbiddenException("This QR code is no longer valid — please ask a Captain for help.");
        }

        var branch = table.Branch;
        var now = DateTime.UtcNow;

        if (!string.IsNullOrWhiteSpace(request.ExistingCustomerSessionToken))
        {
            var continued = await TryContinueSessionAsync(table, request.ExistingCustomerSessionToken, now, cancellationToken);
            if (continued is not null)
            {
                return continued;
            }
        }

        if (table.Status != TableStatus.Available && table.Status != TableStatus.Occupied)
        {
            await LogAsync(branch.Id, table.Id, "table_unavailable", success: false, cancellationToken);
            throw new ForbiddenException("This table isn't currently accepting orders — please ask a Captain for help.");
        }

        if (request.Latitude is null || request.Longitude is null)
        {
            await LogAsync(branch.Id, table.Id, "location_missing", success: false, cancellationToken);
            throw new ForbiddenException("Please enable location to continue.");
        }

        if (branch.Latitude.HasValue && branch.Longitude.HasValue)
        {
            var distance = GeofenceChecker.DistanceMeters(branch.Latitude.Value, branch.Longitude.Value, request.Latitude.Value, request.Longitude.Value);
            if (distance > branch.GeofenceRadiusMeters)
            {
                await LogAsync(branch.Id, table.Id, "out_of_range", success: false, cancellationToken);
                throw new ForbiddenException("You must be at the restaurant to order — please ask a Captain for a Manual Order.");
            }
        }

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
        };
        _context.CustomerSessions.Add(customerSession);
        tableSession.CustomerSessions.Add(customerSession);
        tableSession.LastActivityAt = now;

        _context.AuditLogEntries.Add(new AuditLogEntry
        {
            BranchId = branch.Id,
            TableId = table.Id,
            Action = "geofence_pass",
            ActorType = "Client",
            Success = true,
        });

        await _context.SaveChangesAsync(cancellationToken);

        return ScanResultMapper.ToScanResultDto(customerSession, tableSession, table, branch);
    }

    private async Task<ScanResultDto?> TryContinueSessionAsync(Table table, string existingToken, DateTime now, CancellationToken cancellationToken)
    {
        var existing = await _context.CustomerSessions
            .Include(cs => cs.TableSession).ThenInclude(ts => ts.Table)
            .Include(cs => cs.TableSession).ThenInclude(ts => ts.CustomerSessions)
            .FirstOrDefaultAsync(cs => cs.SessionToken == existingToken, cancellationToken);

        if (existing is null || existing.TableSession.TableId != table.Id)
        {
            return null;
        }

        SessionExpiry.ExpireIfStale(existing.TableSession, now);

        if (existing.Status != CustomerSessionStatus.Active || existing.TableSession.Status != TableSessionStatus.Active)
        {
            await _context.SaveChangesAsync(cancellationToken);
            return null;
        }

        existing.LastActivityAt = now;
        existing.TableSession.LastActivityAt = now;
        await _context.SaveChangesAsync(cancellationToken);

        return ScanResultMapper.ToScanResultDto(existing, existing.TableSession, table, table.Branch);
    }

    private async Task LogAsync(Guid branchId, Guid tableId, string action, bool success, CancellationToken cancellationToken)
    {
        _context.AuditLogEntries.Add(new AuditLogEntry
        {
            BranchId = branchId,
            TableId = tableId,
            Action = action,
            ActorType = "Client",
            Success = success,
        });
        await _context.SaveChangesAsync(cancellationToken);
    }
}
