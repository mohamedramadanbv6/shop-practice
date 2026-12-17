namespace Orders.Domain;

/// <summary>
/// Where an order is in its life. Kept as an enum so the compiler catches a typo,
/// and turned into a lowercase string once, on the way out to the wire.
/// </summary>
public enum OrderStatus
{
    Pending,
    Paid,
    Shipped,
    Cancelled,
}

public static class OrderStatusExtensions
{
    /// <summary>The value clients see: "pending", "paid", "shipped", "cancelled".</summary>
    public static string ToWireName(this OrderStatus status) =>
        status.ToString().ToLowerInvariant();
}
