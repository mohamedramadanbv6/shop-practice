namespace Catalog.Api.Contracts;

/// <summary>
/// Body of POST /products. Every field is nullable or a number with a default, so
/// a missing field reads as a validation error from the use case instead of a
/// binding failure before it runs.
/// </summary>
public sealed record CreateProductRequest(
    string? Sku,
    string? Name,
    string? Category,
    decimal Price,
    int Stock);

/// <summary>
/// Body of every product response. This is the wire format:
/// <c>shared/contracts/catalog.ts</c> mirrors it. StockStatus is derived by the API
/// so both frontends agree on what "low" means.
/// </summary>
public sealed record ProductResponse(
    int Id,
    string Sku,
    string Name,
    string Category,
    decimal Price,
    int Stock,
    string StockStatus);
