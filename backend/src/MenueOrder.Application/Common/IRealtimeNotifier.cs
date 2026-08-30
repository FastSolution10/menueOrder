namespace MenueOrder.Application.Common;

/// <summary>Additive real-time push — never the source of truth. Every event just tells a client "go re-fetch";
/// clients always resolve actual state via the matching REST endpoint.</summary>
public interface IRealtimeNotifier
{
    Task NotifyBranchAsync(Guid branchId, string eventName, object? payload = null, CancellationToken cancellationToken = default);
    Task NotifyTableAsync(Guid tableId, string eventName, object? payload = null, CancellationToken cancellationToken = default);
    Task NotifyStationAsync(Guid stationId, string eventName, object? payload = null, CancellationToken cancellationToken = default);
}
