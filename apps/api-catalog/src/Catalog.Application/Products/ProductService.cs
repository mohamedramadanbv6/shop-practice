using Catalog.Application.Abstractions;
using Catalog.Application.Common;
using Catalog.Domain;

namespace Catalog.Application.Products;

/// <summary>
/// The product use case: check the shape of the request, check the SKU is free,
/// then save. No HTTP and no database type appears here, which is why these rules
/// can be tested without a server.
/// </summary>
public sealed class ProductService(IProductRepository products) : IProductService
{
    public Task<IReadOnlyList<ProductDto>> ListAsync(CancellationToken cancellationToken) =>
        products.ListAsync(cancellationToken);

    public Task<ProductDto?> GetAsync(int id, CancellationToken cancellationToken) =>
        products.FindAsync(id, cancellationToken);

    public async Task<Result<ProductDto>> CreateAsync(CreateProductCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        var errors = ProductValidation.Validate(command);
        if (errors.Count > 0)
        {
            return Result.Invalid<ProductDto>(errors);
        }

        // SKUs are compared in one case everywhere, so two products cannot end up
        // under two spellings of the same code.
        var sku = command.Sku!.Trim().ToUpperInvariant();
        if (await products.SkuExistsAsync(sku, cancellationToken))
        {
            return Result.Invalid<ProductDto>("sku", "A product with this SKU already exists.");
        }

        var product = new Product
        {
            Sku = sku,
            Name = command.Name!.Trim(),
            Category = command.Category!.Trim(),
            Price = command.Price,
            Stock = command.Stock,
        };

        await products.AddAsync(product, cancellationToken);

        return Result.Success(ProductDto.From(product));
    }
}
