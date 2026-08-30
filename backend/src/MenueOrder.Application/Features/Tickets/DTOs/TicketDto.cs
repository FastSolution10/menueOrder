namespace MenueOrder.Application.Features.Tickets.DTOs;

public class TicketItemDto
{
    public Guid OrderItemId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public List<string> ModifierNames { get; set; } = new();
}

public class TicketDto
{
    public Guid Id { get; set; }
    public Guid StationId { get; set; }
    public Guid TableId { get; set; }
    public int TableNumber { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? ReadyAt { get; set; }
    public List<TicketItemDto> Items { get; set; } = new();
}
