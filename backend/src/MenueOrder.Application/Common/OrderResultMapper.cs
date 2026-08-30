using MenueOrder.Application.Features.Orders.DTOs;
using MenueOrder.Domain.Entities;

namespace MenueOrder.Application.Common;

public static class OrderResultMapper
{
    public static OrderDto ToOrderDto(Order order) => new()
    {
        Id = order.Id,
        TableSessionId = order.TableSessionId,
        CustomerSessionId = order.CustomerSessionId,
        SubmittedAt = order.SubmittedAt,
        Items = order.Items.Select(ToOrderItemDto).ToList(),
    };

    public static OrderItemDto ToOrderItemDto(OrderItem item)
    {
        var modifiersTotal = item.Modifiers.Sum(m => m.PriceAdjustmentSnapshot);
        return new OrderItemDto
        {
            Id = item.Id,
            MenuItemId = item.MenuItemId,
            Name = item.ItemNameSnapshot,
            Quantity = item.Quantity,
            UnitPrice = item.UnitPriceSnapshot,
            LineTotal = (item.UnitPriceSnapshot + modifiersTotal) * item.Quantity,
            Status = item.Status.ToString(),
            RejectionReason = item.RejectionReason,
            StationName = item.Station?.Name,
            Modifiers = item.Modifiers.Select(m => new OrderItemModifierDto
            {
                Id = m.Id,
                Name = m.NameSnapshot,
                PriceAdjustment = m.PriceAdjustmentSnapshot,
            }).ToList(),
        };
    }
}
