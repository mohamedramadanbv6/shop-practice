using Catalog.Application.Abstractions;
using Catalog.Application.Products;
using Catalog.Domain;

namespace Catalog.Application.Tests;

/// <summary>
/// An in-memory product store. It exists so the use cases can be tested without a
/// database, a server or a container: that is the point of keeping the rules in
/// the application layer.
/// </summary>
internal sealed class FakeProductRepository : IProductRepository
{
    private readonly List<Product> _products = [];

    public Task<IReadOnlyList<ProductDto>> ListAsync(CancellationToken cancellationToken)
    {
        var found = _products
            .OrderBy(product => product.Name, StringComparer.Ordinal)
            .Select(ProductDto.From)
            .ToList();

        return Task.FromResult<IReadOnlyList<ProductDto>>(found);
    }

    public Task<ProductDto?> FindAsync(int id, CancellationToken cancellationToken)
    {
        var product = _products.FirstOrDefault(candidate => candidate.Id == id);
        return Task.FromResult(product is null ? null : ProductDto.From(product));
    }

    public Task<bool> SkuExistsAsync(string sku, CancellationToken cancellationToken) =>
        Task.FromResult(_products.Any(product => product.Sku == sku));

    public Task AddAsync(Product product, CancellationToken cancellationToken)
    {
        product.Id = _products.Count + 1;
        _products.Add(product);
        return Task.CompletedTask;
    }
}
