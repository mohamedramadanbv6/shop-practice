namespace Orders.Application.Orders;

/// <summary>
/// Everything POST /orders needs, in the application layer's own words.
/// The strings are nullable on purpose: a missing field has to come back as a
/// validation error, not as a binding failure before the use case runs.
/// </summary>
public sealed record CreateOrderCommand(
    string? CustomerName,
    string? ProductSku,
    int Quantity,
    decimal UnitPrice);
