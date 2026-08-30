using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;

namespace MenueOrder.Application.Common;

// TODO(Feature 12): make these branch-configurable "session expiration window" settings.
public static class SessionExpiry
{
    public static readonly TimeSpan CustomerSessionIdleWindow = TimeSpan.FromHours(3);
    public static readonly TimeSpan TableSessionIdleWindow = TimeSpan.FromHours(4);

    /// <summary>Lazily expires a stale table session (and its idle customer sessions) in-memory. Caller must SaveChanges.
    /// Requires <paramref name="tableSession"/>.Table and .CustomerSessions to be loaded.</summary>
    public static void ExpireIfStale(TableSession tableSession, DateTime utcNow)
    {
        if (tableSession.Status != TableSessionStatus.Active)
        {
            return;
        }

        foreach (var customerSession in tableSession.CustomerSessions)
        {
            if (customerSession.Status == CustomerSessionStatus.Active
                && utcNow - customerSession.LastActivityAt > CustomerSessionIdleWindow)
            {
                customerSession.Status = CustomerSessionStatus.Expired;
            }
        }

        var stillActive = tableSession.CustomerSessions.Any(cs => cs.Status == CustomerSessionStatus.Active);
        if (!stillActive && utcNow - tableSession.LastActivityAt > TableSessionIdleWindow)
        {
            tableSession.Status = TableSessionStatus.Closed;
            tableSession.ClosedAt = utcNow;
            if (tableSession.Table.Status == TableStatus.Occupied)
            {
                tableSession.Table.Status = TableStatus.Available;
            }
        }
    }
}
