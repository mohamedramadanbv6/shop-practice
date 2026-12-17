using Catalog.Application.Abstractions;
using Catalog.Application.Products;
using Catalog.Domain;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Infrastructure.Persistence;

/// <summary>
/// Reads are loaded and mapped in memory rather than projected in SQL, because
/// the DTO derives the stock status. The table is small; the moment it is not,
/// project the raw columns in SQL and build the DTO from them.
/// </summary>
internal sealed class ProductRepository(CatalogDbContext db) : IProductRepository
{
    public async Task<IReadOnlyList<ProductDto>> ListAsync(CancellationToken cancellationToken)
    {
        var products = await db.Products
            .AsNoTracking()
            .OrderBy(product => product.Name)
            .ToListAsync(cancellationToken);

        return products.Select(ProductDto.From).ToList();
    }

    public async Task<ProductDto?> FindAsync(int id, CancellationToken cancellationToken)
    {
        var product = await db.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(candidate => candidate.Id == id, cancellationToken);

        return product is null ? null : ProductDto.From(product);
    }

    public Task<bool> SkuExistsAsync(string sku, CancellationToken cancellationToken) =>
        db.Products.AnyAsync(product => product.Sku == sku, cancellationToken);

    public async Task AddAsync(Product product, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(product);

        db.Products.Add(product);
        await db.SaveChangesAsync(cancellationToken);
    }
}
