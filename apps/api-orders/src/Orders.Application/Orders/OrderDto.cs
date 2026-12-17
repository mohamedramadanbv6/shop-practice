using Orders.Domain;

namespace Orders.Application.Orders;

/// <summary>
/// An order as the application layer hands it on. The total is computed here and
/// not in the client, so there is exactly one place that can get the arithmetic
/// wrong, and it is covered by a test.
/// </summary>
public sealed record OrderDto(
    int Id,
    string CustomerName,
    string ProductSku,
    int Quantity,
    decimal UnitPrice,
    decimal Total,
    string Status,
    DateTime CreatedAt)
{
    public static OrderDto From(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);

        return new OrderDto(
            order.Id,
            order.CustomerName,
            order.ProductSku,
            order.Quantity,
            order.UnitPrice,
            order.Quantity * order.UnitPrice,
            order.Status.ToWireName(),
            order.CreatedAt);
    }
}
