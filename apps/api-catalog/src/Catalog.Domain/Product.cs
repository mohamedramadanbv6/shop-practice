namespace Catalog.Domain;

/// <summary>
/// A product the shop sells. The SKU is the identity people and other services
/// use; the number is only the database's own key.
/// </summary>
public sealed class Product
{
    public int Id { get; set; }

    public string Sku { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int Stock { get; set; }
}
