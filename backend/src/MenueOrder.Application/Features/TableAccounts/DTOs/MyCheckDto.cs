namespace MenueOrder.Application.Features.TableAccounts.DTOs;

/// <summary>Customer Check View — their own breakdown plus the shared table grand total, nothing about other customers.</summary>
public class MyCheckDto
{
    public int TableNumber { get; set; }
    public decimal TableGrandTotal { get; set; }
    public TableAccountCustomerDto MyBreakdown { get; set; } = null!;
}
