namespace MenueOrder.Application.Features.Tables.DTOs;

public class TableDto
{
    public Guid Id { get; set; }
    public Guid BranchId { get; set; }
    public int TableNumber { get; set; }
    public string Status { get; set; } = string.Empty;
    public string QrToken { get; set; } = string.Empty;
    public DateTime QrGeneratedAt { get; set; }
}
