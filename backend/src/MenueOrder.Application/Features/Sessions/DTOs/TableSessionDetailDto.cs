namespace MenueOrder.Application.Features.Sessions.DTOs;

public class TableSessionDetailDto
{
    public Guid Id { get; set; }
    public Guid TableId { get; set; }
    public int TableNumber { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime StartedAt { get; set; }
    public List<CustomerSessionInfoDto> CustomerSessions { get; set; } = new();
}
