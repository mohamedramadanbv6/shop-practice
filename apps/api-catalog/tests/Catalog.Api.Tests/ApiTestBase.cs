using System.Net;
using System.Net.Http.Json;
using Catalog.Api.Contracts;

namespace Catalog.Api.Tests;

/// <summary>Shared plumbing: an HTTP client over the in-memory host and a few builders.</summary>
public abstract class ApiTestBase : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    protected ApiTestBase(ApiFactory factory)
    {
        ArgumentNullException.ThrowIfNull(factory);
        _factory = factory;
        Client = factory.CreateClient();
    }

    protected HttpClient Client { get; }

    protected Task<HttpResponseMessage> PostProductAsync(
        string sku = "SKU-1",
        string name = "Keyboard",
        string category = "Input",
        decimal price = 199.50m,
        int stock = 12)
    {
        return Client.PostAsJsonAsync(
            "/products",
            new CreateProductRequest(sku, name, category, price, stock));
    }

    protected async Task<ProductResponse> CreateProductAsync(
        string sku = "SKU-1",
        string name = "Keyboard",
        string category = "Input",
        decimal price = 199.50m,
        int stock = 12)
    {
        var response = await PostProductAsync(sku, name, category, price, stock);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var product = await response.Content.ReadFromJsonAsync<ProductResponse>();
        Assert.NotNull(product);
        return product;
    }
}
