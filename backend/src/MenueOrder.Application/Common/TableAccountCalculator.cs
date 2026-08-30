using MenueOrder.Application.Features.TableAccounts.DTOs;
using MenueOrder.Domain.Entities;
using MenueOrder.Domain.Enums;

namespace MenueOrder.Application.Common;

/// <summary>Aggregates approved/served items into a per-customer, split-by-CustomerSession table account.
/// Used both for the live pre-generation preview and to compute the numbers a Check freezes.</summary>
public static class TableAccountCalculator
{
    public static TableAccountDto Calculate(
        TableSession tableSession,
        IReadOnlyCollection<CustomerSession> customerSessions,
        IReadOnlyCollection<OrderItem> billableItems,
        decimal taxRatePercent,
        decimal serviceChargePercent,
        decimal discountAmount,
        string? discountLabel)
    {
        var itemsByCustomer = billableItems.ToLookup(i => i.Order.CustomerSessionId);
        var tableSubtotal = billableItems.Sum(LineTotal);

        var customers = customerSessions.Select(cs =>
        {
            var items = itemsByCustomer[cs.Id].ToList();
            var customerSubtotal = items.Sum(LineTotal);
            var share = tableSubtotal == 0 ? 0 : customerSubtotal / tableSubtotal;
            var discountShare = Math.Round(discountAmount * share, 2);
            var taxableBase = customerSubtotal - discountShare;
            var taxShare = Math.Round(taxableBase * taxRatePercent / 100, 2);
            var serviceShare = Math.Round(taxableBase * serviceChargePercent / 100, 2);

            return new TableAccountCustomerDto
            {
                CustomerSessionId = cs.Id,
                CustomerSessionLabel = cs.Label,
                Items = items.Select(OrderResultMapper.ToOrderItemDto).ToList(),
                Subtotal = customerSubtotal,
                DiscountShare = discountShare,
                TaxShare = taxShare,
                ServiceChargeShare = serviceShare,
                Total = customerSubtotal - discountShare + taxShare + serviceShare,
            };
        }).ToList();

        var discountedSubtotal = tableSubtotal - discountAmount;
        var taxAmount = Math.Round(discountedSubtotal * taxRatePercent / 100, 2);
        var serviceChargeAmount = Math.Round(discountedSubtotal * serviceChargePercent / 100, 2);

        return new TableAccountDto
        {
            TableSessionId = tableSession.Id,
            TableId = tableSession.TableId,
            TableNumber = tableSession.Table.TableNumber,
            GuestCount = customerSessions.Count,
            StartedAt = tableSession.StartedAt,
            Customers = customers,
            Subtotal = tableSubtotal,
            DiscountAmount = discountAmount,
            DiscountLabel = discountLabel,
            TaxAmount = taxAmount,
            ServiceChargeAmount = serviceChargeAmount,
            GrandTotal = discountedSubtotal + taxAmount + serviceChargeAmount,
        };
    }

    /// <summary>Only Approved/Served items ever appear on a check — Pending and Rejected/Cancelled never do.</summary>
    public static bool IsBillable(OrderItemStatus status) =>
        status is OrderItemStatus.Approved or OrderItemStatus.Preparing or OrderItemStatus.Ready or OrderItemStatus.Served;

    /// <summary>Rebuilds the display DTO from a frozen Check + its breakdowns — numbers come from the Check,
    /// the item listing is re-derived live from OrderItems (harmless: they don't change after generation in the normal flow).</summary>
    public static TableAccountDto FromCheck(TableSession tableSession, Check check, IReadOnlyCollection<OrderItem> billableItems)
    {
        var itemsByCustomer = billableItems.ToLookup(i => i.Order.CustomerSessionId);
        return new TableAccountDto
        {
            TableSessionId = tableSession.Id,
            TableId = tableSession.TableId,
            TableNumber = tableSession.Table.TableNumber,
            GuestCount = tableSession.CustomerSessions.Count,
            StartedAt = tableSession.StartedAt,
            Customers = check.CustomerBreakdowns.Select(b => new TableAccountCustomerDto
            {
                CustomerSessionId = b.CustomerSessionId,
                CustomerSessionLabel = b.CustomerSessionLabel,
                Items = itemsByCustomer[b.CustomerSessionId].Select(OrderResultMapper.ToOrderItemDto).ToList(),
                Subtotal = b.Subtotal,
                DiscountShare = b.DiscountShare,
                TaxShare = b.TaxShare,
                ServiceChargeShare = b.ServiceChargeShare,
                Total = b.Total,
            }).ToList(),
            Subtotal = check.Subtotal,
            DiscountAmount = check.DiscountAmount,
            DiscountLabel = check.DiscountLabel,
            TaxAmount = check.TaxAmount,
            ServiceChargeAmount = check.ServiceChargeAmount,
            GrandTotal = check.GrandTotal,
            IsGenerated = true,
            CheckId = check.Id,
            GeneratedAt = check.GeneratedAt,
        };
    }

    private static decimal LineTotal(OrderItem item) =>
        (item.UnitPriceSnapshot + item.Modifiers.Sum(m => m.PriceAdjustmentSnapshot)) * item.Quantity;
}
