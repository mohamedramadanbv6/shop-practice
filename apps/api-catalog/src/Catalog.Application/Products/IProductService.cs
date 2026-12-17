using Catalog.Application.Common;

namespace Catalog.Application.Products;

/// <summary>The product use cases. One interface, so the API depends on the contract and not on the class.</summary>
public interface IProductService
{
    Task<IReadOnlyList<ProductDto>> ListAsync(CancellationToken cancellationToken);

    Task<ProductDto?> GetAsync(int id, CancellationToken cancellationToken);

    Task<Result<ProductDto>> CreateAsync(CreateProductCommand command, CancellationToken cancellationToken);
}
