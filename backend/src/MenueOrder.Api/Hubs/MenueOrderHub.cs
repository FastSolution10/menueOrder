using Microsoft.AspNetCore.SignalR;

namespace MenueOrder.Api.Hubs;

/// <summary>One hub connection per client, joined to branch/table/station groups as relevant.
/// Anonymous — Clients have no login, so group membership is trust-by-possession of the branch/table/
/// station id (the same trust model already used for QR/session tokens), not an ASP.NET auth check.</summary>
public class MenueOrderHub : Hub
{
    public Task JoinBranch(Guid branchId) => Groups.AddToGroupAsync(Context.ConnectionId, GroupNames.Branch(branchId));

    public Task LeaveBranch(Guid branchId) => Groups.RemoveFromGroupAsync(Context.ConnectionId, GroupNames.Branch(branchId));

    public Task JoinTable(Guid tableId) => Groups.AddToGroupAsync(Context.ConnectionId, GroupNames.Table(tableId));

    public Task LeaveTable(Guid tableId) => Groups.RemoveFromGroupAsync(Context.ConnectionId, GroupNames.Table(tableId));

    public Task JoinStation(Guid stationId) => Groups.AddToGroupAsync(Context.ConnectionId, GroupNames.Station(stationId));

    public Task LeaveStation(Guid stationId) => Groups.RemoveFromGroupAsync(Context.ConnectionId, GroupNames.Station(stationId));
}

public static class GroupNames
{
    public static string Branch(Guid branchId) => $"branch-{branchId}";
    public static string Table(Guid tableId) => $"table-{tableId}";
    public static string Station(Guid stationId) => $"station-{stationId}";
}
