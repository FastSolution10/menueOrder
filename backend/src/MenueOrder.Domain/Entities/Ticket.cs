using MenueOrder.Domain.Common;
using MenueOrder.Domain.Enums;

namespace MenueOrder.Domain.Entities;

/// <summary>One station's slice of an approval batch — items approved together for the same station and table.</summary>
public class Ticket : BaseEntity
{
    public Guid StationId { get; set; }
    public Guid TableId { get; set; }
    public Guid BranchId { get; set; }
    public TicketStatus Status { get; set; } = TicketStatus.New;
    public DateTime? ReadyAt { get; set; }

    public Station Station { get; set; } = null!;
    public Table Table { get; set; } = null!;
    public List<OrderItem> Items { get; set; } = new();
}
