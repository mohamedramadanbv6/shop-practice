using Catalog.Application.Products;
using Catalog.Domain;

namespace Catalog.Application.Abstractions;

/// <summary>
/// What the application layer needs from product storage. The interface lives
/// here and the Entity Framework implementation lives in the infrastructure
/// layer, so the use cases can be tested with a fake.
/// </summary>
public interface IProductRepository
{
    Task<IReadOnlyList<ProductDto>> ListAsync(CancellationToken cancellationToken);

    Task<ProductDto?> FindAsync(int id, CancellationToken cancellationToken);

    Task<bool> SkuExistsAsync(string sku, CancellationToken cancellationToken);

    Task AddAsync(Product product, CancellationToken cancellationToken);
}
