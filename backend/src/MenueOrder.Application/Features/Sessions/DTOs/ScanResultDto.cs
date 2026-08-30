namespace MenueOrder.Application.Features.Sessions.DTOs;

public class ScanResultDto
{
    public Guid TableSessionId { get; set; }
    public Guid CustomerSessionId { get; set; }
    public string CustomerSessionToken { get; set; } = string.Empty;
    public string CustomerSessionLabel { get; set; } = string.Empty;
    public Guid TableId { get; set; }
    public int TableNumber { get; set; }
    public Guid BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
}
