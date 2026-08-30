namespace MenueOrder.Application.Common;

public static class RejectionReasons
{
    public static readonly string[] Allowed =
    [
        "Out of stock",
        "Duplicate",
        "Customer cancelled",
        "Other",
    ];
}
