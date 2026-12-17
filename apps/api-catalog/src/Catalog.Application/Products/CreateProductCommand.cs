namespace Catalog.Application.Products;

/// <summary>
/// Everything POST /products needs, in the application layer's own words.
/// The strings are nullable on purpose: a missing field has to come back as a
/// validation error, not as a binding failure before the use case runs.
/// </summary>
public sealed record CreateProductCommand(
    string? Sku,
    string? Name,
    string? Category,
    decimal Price,
    int Stock);
