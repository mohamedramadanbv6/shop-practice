using System.Net;
using System.Net.Http.Json;
using Orders.Api.Contracts;

namespace Orders.Api.Tests;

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
