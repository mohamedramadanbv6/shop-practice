using Orders.Application.Common;
using Orders.Application.Orders;

namespace Orders.Application.Tests;

/// <summary>
/// The order use case on its own: no HTTP, no SQLite, no web server. These tests
/// run in milliseconds because the layer below is a fake.
/// </summary>
public sealed class OrderServiceTests
{
    private readonly FakeOrderRepository _orders = new();
    private readonly OrderService _service;

    public OrderServiceTests()
    {
        _service = new OrderService(_orders, TimeProvider.System);
    }

    [Fact]
    public async Task CreateAsync_ForAValidOrder_ReturnsTheTotalTheClientWillShow()
    {
        var result = await _service.CreateAsync(
            new CreateOrderCommand("mohamed", "sku-1", 2, 199.50m),
            CancellationToken.None);

        Assert.Equal(ResultStatus.Success, result.Status);
        Assert.NotNull(result.Value);
        Assert.Equal(399.00m, result.Value.Total);
        Assert.Equal("pending", result.Value.Status);
    }

    [Fact]
    public async Task CreateAsync_WritesTheSkuInOneCaseWhateverTheClientSent()
    {
        var result = await _service.CreateAsync(
            new CreateOrderCommand("mohamed", " sku-1 ", 1, 10m),
            CancellationToken.None);

        Assert.Equal(ResultStatus.Success, result.Status);
        Assert.NotNull(result.Value);
        Assert.Equal("SKU-1", result.Value.ProductSku);
    }

    [Fact]
    public async Task CreateAsync_WithNoCustomerName_ReportsTheErrorOnCustomerName()
    {
        var result = await _service.CreateAsync(
            new CreateOrderCommand("  ", "sku-1", 1, 10m),
            CancellationToken.None);

        Assert.Equal(ResultStatus.Invalid, result.Status);
        Assert.Equal("customerName", Assert.Single(result.ValidationErrors).Field);
    }

    [Fact]
    public async Task CreateAsync_WithAQuantityOfZero_ReportsTheErrorOnQuantity()
    {
        var result = await _service.CreateAsync(
            new CreateOrderCommand("mohamed", "sku-1", 0, 10m),
            CancellationToken.None);

        Assert.Equal(ResultStatus.Invalid, result.Status);
        Assert.Equal("quantity", Assert.Single(result.ValidationErrors).Field);
    }

    [Fact]
    public async Task CreateAsync_WithANegativePrice_ReportsTheErrorOnUnitPrice()
    {
        var result = await _service.CreateAsync(
            new CreateOrderCommand("mohamed", "sku-1", 1, -1m),
            CancellationToken.None);

        Assert.Equal(ResultStatus.Invalid, result.Status);
        Assert.Equal("unitPrice", Assert.Single(result.ValidationErrors).Field);
    }

    [Fact]
    public async Task ListAsync_ReturnsTheNewestOrderFirst()
    {
        await _service.CreateAsync(new CreateOrderCommand("first", "sku-1", 1, 10m), CancellationToken.None);
        await _service.CreateAsync(new CreateOrderCommand("second", "sku-2", 1, 10m), CancellationToken.None);

        var all = await _service.ListAsync(CancellationToken.None);

        Assert.Equal(2, all.Count);
        Assert.Equal("second", all[0].CustomerName);
    }

    [Fact]
    public async Task GetAsync_ForAnUnknownOrder_ReturnsNull()
    {
        Assert.Null(await _service.GetAsync(4242, CancellationToken.None));
    }
}
