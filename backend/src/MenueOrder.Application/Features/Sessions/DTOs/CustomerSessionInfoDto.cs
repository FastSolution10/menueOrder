using MenueOrder.Application.Features.Orders.DTOs;

namespace MenueOrder.Application.Features.Sessions.DTOs;

public class CustomerSessionInfoDto
{
    public Guid Id { get; set; }
    public string Label { get; set; } = string.Empty;
    public bool IsManual { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime LastActivityAt { get; set; }
    public List<OrderDto> Orders { get; set; } = new();
}
