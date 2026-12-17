using Catalog.Application.Common;
using Catalog.Application.Products;

namespace Catalog.Application.Tests;

/// <summary>
/// The product use case on its own: no HTTP, no SQLite, no web server. These tests
/// run in milliseconds because the layer below is a fake.
/// </summary>
public sealed class ProductServiceTests
{
    private readonly FakeProductRepository _products = new();
    private readonly ProductService _service;

    public ProductServiceTests()
    {
        _service = new ProductService(_products);
    }

    [Fact]
    public async Task CreateAsync_ForAValidProduct_ReturnsItWithItsStockStatus()
    {
        var result = await _service.CreateAsync(
            new CreateProductCommand("sku-1", "Keyboard", "Input", 199.50m, 12),
            CancellationToken.None);

        Assert.Equal(ResultStatus.Success, result.Status);
        Assert.NotNull(result.Value);
        Assert.Equal("SKU-1", result.Value.Sku);
        Assert.Equal("in", result.Value.StockStatus);
    }

    [Fact]
    public async Task CreateAsync_ForAProductWithTwoUnitsLeft_ReportsLowStock()
    {
        var result = await _service.CreateAsync(
            new CreateProductCommand("sku-2", "Mouse", "Input", 99m, 2),
            CancellationToken.None);

        Assert.NotNull(result.Value);
        Assert.Equal("low", result.Value.StockStatus);
    }

    [Fact]
    public async Task CreateAsync_WithASkuThatAlreadyExists_ReportsTheErrorOnSku()
    {
        await _service.CreateAsync(
            new CreateProductCommand("sku-1", "Keyboard", "Input", 199.50m, 12),
            CancellationToken.None);

        var result = await _service.CreateAsync(
            new CreateProductCommand("SKU-1", "Keyboard again", "Input", 199.50m, 1),
            CancellationToken.None);

        Assert.Equal(ResultStatus.Invalid, result.Status);
        Assert.Equal("sku", Assert.Single(result.ValidationErrors).Field);
    }

    [Fact]
    public async Task CreateAsync_WithNoName_ReportsTheErrorOnName()
    {
        var result = await _service.CreateAsync(
            new CreateProductCommand("sku-1", "   ", "Input", 10m, 1),
            CancellationToken.None);

        Assert.Equal(ResultStatus.Invalid, result.Status);
        Assert.Equal("name", Assert.Single(result.ValidationErrors).Field);
    }

    [Fact]
    public async Task CreateAsync_WithANegativeStock_ReportsTheErrorOnStock()
    {
        var result = await _service.CreateAsync(
            new CreateProductCommand("sku-1", "Keyboard", "Input", 10m, -1),
            CancellationToken.None);

        Assert.Equal(ResultStatus.Invalid, result.Status);
        Assert.Equal("stock", Assert.Single(result.ValidationErrors).Field);
    }

    [Fact]
    public void StockStatusFor_CountsDownFromInToLowToOut()
    {
        Assert.Equal("in", ProductDto.StockStatusFor(50));
        Assert.Equal("low", ProductDto.StockStatusFor(ProductDto.LowStockThreshold - 1));
        Assert.Equal("out", ProductDto.StockStatusFor(0));
    }

    [Fact]
    public async Task GetAsync_ForAnUnknownProduct_ReturnsNull()
    {
        Assert.Null(await _service.GetAsync(4242, CancellationToken.None));
    }
}
