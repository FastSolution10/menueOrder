namespace MenueOrder.Application.Features.Orders.DTOs;

public class OrderItemModifierDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal PriceAdjustment { get; set; }
}

public class OrderItemDto
{
    public Guid Id { get; set; }
    public Guid MenuItemId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? RejectionReason { get; set; }
    public string? StationName { get; set; }
    public List<OrderItemModifierDto> Modifiers { get; set; } = new();
}

public class OrderDto
{
    public Guid Id { get; set; }
    public Guid TableSessionId { get; set; }
    public Guid CustomerSessionId { get; set; }
    public DateTime SubmittedAt { get; set; }
    public List<OrderItemDto> Items { get; set; } = new();
}
