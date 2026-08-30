using MenueOrder.Application.Features.Sessions.DTOs;
using MenueOrder.Domain.Entities;

namespace MenueOrder.Application.Common;

public static class ScanResultMapper
{
    public static ScanResultDto ToScanResultDto(CustomerSession customerSession, TableSession tableSession, Table table, Branch branch) => new()
    {
        TableSessionId = tableSession.Id,
        CustomerSessionId = customerSession.Id,
        CustomerSessionToken = customerSession.SessionToken,
        CustomerSessionLabel = customerSession.Label,
        TableId = table.Id,
        TableNumber = table.TableNumber,
        BranchId = branch.Id,
        BranchName = branch.Name,
    };
}
