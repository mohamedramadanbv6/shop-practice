namespace Orders.Domain;

/// <summary>
/// One order: a customer asked for a number of units of a product, at the price
/// that was agreed when the order was placed.
/// </summary>
/// <remarks>
/// The price is copied onto the order on purpose. The catalog owns the product
/// and can change its price tomorrow; this order must keep the number the
/// customer actually agreed to. That is also why there is no foreign key to the
/// catalog here: the two APIs own separate databases, and an order only needs the
/// SKU as a label.
/// </remarks>
public sealed class Order
{
    public int Id { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public string ProductSku { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    public DateTime CreatedAt { get; set; }
}
