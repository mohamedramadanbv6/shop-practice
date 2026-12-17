using System.Net;
using System.Net.Http.Json;
using Catalog.Api.Contracts;

namespace Catalog.Api.Tests;

public sealed class ProductsAndHealthTests(ApiFactory factory) : ApiTestBase(factory)
{
    [Fact]
    public async Task Health_ReturnsOk()
    {
        var response = await Client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<HealthDocument>();
        Assert.NotNull(body);
        Assert.Equal("ok", body.Status);
    }

    [Fact]
    public async Task Version_IsAlwaysReadable()
    {
        var response = await Client.GetAsync("/version");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task CreatedProductAppearsInTheListWithItsStockStatus()
    {
        var product = await CreateProductAsync(sku: "KB-1", name: "Keyboard", stock: 2);

        var products = await Client.GetFromJsonAsync<List<ProductResponse>>("/products");

        Assert.NotNull(products);
        var found = Assert.Single(products, candidate => candidate.Id == product.Id);
        Assert.Equal("KB-1", found.Sku);
        Assert.Equal("low", found.StockStatus);
    }

    [Fact]
    public async Task UnknownProduct_ReturnsNotFound()
    {
        var response = await Client.GetAsync("/products/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task ASecondProductWithTheSameSku_ReturnsValidationProblem()
    {
        await CreateProductAsync(sku: "KB-1");

        var response = await PostProductAsync(sku: "kb-1");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<ProblemDocument>();
        Assert.NotNull(problem);
        Assert.NotNull(problem.Errors);
        Assert.Contains("sku", problem.Errors.Keys, StringComparer.Ordinal);
    }

    private sealed record HealthDocument(string? Status);

    private sealed record ProblemDocument(Dictionary<string, string[]>? Errors);
}
