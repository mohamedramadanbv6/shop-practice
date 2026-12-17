using System.Net;
using System.Net.Http.Json;
using Orders.Api.Contracts;

namespace Orders.Api.Tests;

public sealed class OrdersAndHealthTests(ApiFactory factory) : ApiTestBase(factory)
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
    public async Task CreatedOrderAppearsInTheListWithItsTotal()
    {
        var order = await CreateOrderAsync("mohamed", "SKU-1", 3, 10m);

        var orders = await Client.GetFromJsonAsync<List<OrderResponse>>("/orders");

        Assert.NotNull(orders);
        var found = Assert.Single(orders, candidate => candidate.Id == order.Id);
        Assert.Equal(30m, found.Total);
        Assert.Equal("pending", found.Status);
    }

    [Fact]
    public async Task UnknownOrder_ReturnsNotFound()
    {
        var response = await Client.GetAsync("/orders/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task AnOrderWithNoCustomerName_ReturnsValidationProblem()
    {
        var response = await PostOrderAsync(customerName: "  ");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<ProblemDocument>();
        Assert.NotNull(problem);
        Assert.NotNull(problem.Errors);
        Assert.Contains("customerName", problem.Errors.Keys, StringComparer.Ordinal);
    }

    private sealed record HealthDocument(string? Status);

    private sealed record ProblemDocument(Dictionary<string, string[]>? Errors);
}
