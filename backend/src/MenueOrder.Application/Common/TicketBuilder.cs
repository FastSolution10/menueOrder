using MenueOrder.Domain.Entities;

namespace MenueOrder.Application.Common;

/// <summary>Splits one approval batch into one Ticket per station — items with no assigned station get no ticket.</summary>
public static class TicketBuilder
{
    public static void CreateTicketsForBatch(IApplicationDbContext context, IReadOnlyCollection<OrderItem> approvedItems, Guid branchId, Guid tableId)
    {
        var groups = approvedItems.Where(i => i.StationId.HasValue).GroupBy(i => i.StationId!.Value);
        foreach (var group in groups)
        {
            var ticket = new Ticket
            {
                StationId = group.Key,
                TableId = tableId,
                BranchId = branchId,
            };
            foreach (var item in group)
            {
                item.Ticket = ticket;
            }
            context.Tickets.Add(ticket);
        }
    }
}
