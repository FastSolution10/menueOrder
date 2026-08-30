namespace MenueOrder.Domain.Enums;

public enum OrderItemStatus
{
    PendingApproval,
    Approved,
    Rejected,
    Preparing,
    Ready,
    Served,
    Cancelled,
}
