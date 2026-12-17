using System.Net;
using System.Net.Http.Json;
using Catalog.Api.Contracts;

namespace Catalog.Api.Tests;

/// <summary>
/// Shared plumbing: an HTTP client over the in-memory host and a few builders.
/// The factory is built per test, and xUnit creates a new test class instance for
/// every test, so each test starts on its own empty database and cannot trip over
/// rows another test created.
/// </summary>
public abstract class ApiTestBase : IDisposable
{
    private readonly ApiFactory _factory;

    protected ApiTestBase()
    {
        _factory = new ApiFactory();
        Client = _factory.CreateClient();
    }

    protected HttpClient Client { get; }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!disposing)
        {
            return;
        }

        Client.Dispose();
        _factory.Dispose();
    }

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
