using System.Net;
using System.Net.Http.Json;
using Orders.Api.Contracts;

namespace Orders.Api.Tests;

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

    protected Task<HttpResponseMessage> PostOrderAsync(
        string customerName = "mohamed",
        string productSku = "SKU-1",
        int quantity = 2,
        decimal unitPrice = 99.50m)
    {
        return Client.PostAsJsonAsync(
            "/orders",
            new CreateOrderRequest(customerName, productSku, quantity, unitPrice));
    }

    protected async Task<OrderResponse> CreateOrderAsync(
        string customerName = "mohamed",
        string productSku = "SKU-1",
        int quantity = 2,
        decimal unitPrice = 99.50m)
    {
        var response = await PostOrderAsync(customerName, productSku, quantity, unitPrice);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var order = await response.Content.ReadFromJsonAsync<OrderResponse>();
        Assert.NotNull(order);
        return order;
    }
}
