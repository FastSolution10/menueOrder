using MenueOrder.Api.Hubs;
using MenueOrder.Application.Common;
using Microsoft.AspNetCore.SignalR;

namespace MenueOrder.Api.Services;

public class RealtimeNotifier : IRealtimeNotifier
{
    private readonly IHubContext<MenueOrderHub> _hub;

    public RealtimeNotifier(IHubContext<MenueOrderHub> hub)
    {
        _hub = hub;
    }

    public Task NotifyBranchAsync(Guid branchId, string eventName, object? payload = null, CancellationToken cancellationToken = default) =>
        _hub.Clients.Group(GroupNames.Branch(branchId)).SendAsync(eventName, payload, cancellationToken);

    public Task NotifyTableAsync(Guid tableId, string eventName, object? payload = null, CancellationToken cancellationToken = default) =>
        _hub.Clients.Group(GroupNames.Table(tableId)).SendAsync(eventName, payload, cancellationToken);

    public Task NotifyStationAsync(Guid stationId, string eventName, object? payload = null, CancellationToken cancellationToken = default) =>
        _hub.Clients.Group(GroupNames.Station(stationId)).SendAsync(eventName, payload, cancellationToken);
}
