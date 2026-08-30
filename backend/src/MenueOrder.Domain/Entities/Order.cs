using MenueOrder.Domain.Common;

namespace MenueOrder.Domain.Entities;

public class Order : BaseEntity
{
    public Guid CustomerSessionId { get; set; }
    public Guid TableSessionId { get; set; }
    public Guid BranchId { get; set; }
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

    public CustomerSession CustomerSession { get; set; } = null!;
    public TableSession TableSession { get; set; } = null!;
    public List<OrderItem> Items { get; set; } = new();
}
