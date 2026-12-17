using Catalog.Domain;

namespace Catalog.Application.Products;

/// <summary>
/// A product as the application layer hands it on. <see cref="StockStatus"/> is
/// derived here, not in the client, so both frontends show the same three states
/// for the same number and the rule lives next to the data.
/// </summary>
public sealed record ProductDto(
    int Id,
    string Sku,
    string Name,
    string Category,
    decimal Price,
    int Stock,
    string StockStatus)
{
    /// <summary>Below this many units, the shelf is treated as running out.</summary>
    public const int LowStockThreshold = 5;

    public static ProductDto From(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);

        return new ProductDto(
            product.Id,
            product.Sku,
            product.Name,
            product.Category,
            product.Price,
            product.Stock,
            StockStatusFor(product.Stock));
    }

    public static string StockStatusFor(int stock) => stock switch
    {
        <= 0 => "out",
        < LowStockThreshold => "low",
        _ => "in",
    };
}
