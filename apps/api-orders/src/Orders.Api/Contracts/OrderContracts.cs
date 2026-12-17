namespace Orders.Api.Contracts;

/// <summary>
/// Body of POST /orders. Every field is nullable or a number with a default, so a
/// missing field reads as a validation error from the use case instead of a
/// binding failure before it runs.
/// </summary>
public sealed record CreateOrderRequest(
    string? CustomerName,
    string? ProductSku,
    int Quantity,
    decimal UnitPrice);

/// <summary>
/// Body of every order response. This is the wire format: the shape
/// <c>shared/contracts/orders.ts</c> mirrors. Total and status are computed by the
/// API so no client has to re-derive them.
/// </summary>
public sealed record OrderResponse(
    int Id,
    string CustomerName,
    string ProductSku,
    int Quantity,
    decimal UnitPrice,
    decimal Total,
    string Status,
    DateTimeOffset CreatedAt);
