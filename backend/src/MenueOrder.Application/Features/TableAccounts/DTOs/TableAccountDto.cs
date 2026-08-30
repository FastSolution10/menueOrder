using MenueOrder.Application.Features.Orders.DTOs;

namespace MenueOrder.Application.Features.TableAccounts.DTOs;

public class TableAccountCustomerDto
{
    public Guid CustomerSessionId { get; set; }
    public string CustomerSessionLabel { get; set; } = string.Empty;
    public List<OrderItemDto> Items { get; set; } = new();
    public decimal Subtotal { get; set; }
    public decimal DiscountShare { get; set; }
    public decimal TaxShare { get; set; }
    public decimal ServiceChargeShare { get; set; }
    public decimal Total { get; set; }
}

public class TableAccountDto
{
    public Guid TableSessionId { get; set; }
    public Guid TableId { get; set; }
    public int TableNumber { get; set; }
    public int GuestCount { get; set; }
    public DateTime StartedAt { get; set; }
    public List<TableAccountCustomerDto> Customers { get; set; } = new();
    public decimal Subtotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public string? DiscountLabel { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal ServiceChargeAmount { get; set; }
    public decimal GrandTotal { get; set; }
    public bool IsGenerated { get; set; }
    public Guid? CheckId { get; set; }
    public DateTime? GeneratedAt { get; set; }
}
