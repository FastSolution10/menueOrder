using MenueOrder.Application.Features.Tickets.DTOs;
using MenueOrder.Domain.Entities;

namespace MenueOrder.Application.Common;

public static class TicketResultMapper
{
    public static TicketDto ToTicketDto(Ticket ticket) => new()
    {
        Id = ticket.Id,
        StationId = ticket.StationId,
        TableId = ticket.TableId,
        TableNumber = ticket.Table.TableNumber,
        Status = ticket.Status.ToString(),
        CreatedAt = ticket.CreatedAt,
        ReadyAt = ticket.ReadyAt,
        Items = ticket.Items.Select(i => new TicketItemDto
        {
            OrderItemId = i.Id,
            Name = i.ItemNameSnapshot,
            Quantity = i.Quantity,
            ModifierNames = i.Modifiers.Select(m => m.NameSnapshot).ToList(),
        }).ToList(),
    };
}
