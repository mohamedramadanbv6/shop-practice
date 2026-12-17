using Orders.Api.Contracts;
using Orders.Api.Http;
using Orders.Application.Orders;

namespace Orders.Api.Endpoints;

/// <summary>
/// HTTP in, HTTP out. Every endpoint does the same three things: turn the request
/// into a command, call one use case, and turn the result into a response.
/// </summary>
internal static class OrderEndpoints
{
    public static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder app)
    {
        var orders = app.MapGroup("/orders");

        orders.MapGet("/", async (IOrderService service, CancellationToken cancellationToken) =>
        {
            var all = await service.ListAsync(cancellationToken);
            return Results.Ok(all.Select(order => order.ToResponse()).ToList());
        })
        .WithName("ListOrders");

        orders.MapGet("/{id:int}", async (int id, IOrderService service, CancellationToken cancellationToken) =>
        {
            var order = await service.GetAsync(id, cancellationToken);
            return order is null ? Results.NotFound() : Results.Ok(order.ToResponse());
        })
        .WithName("GetOrder");

        orders.MapPost("/", async (
            CreateOrderRequest request,
            IOrderService service,
            CancellationToken cancellationToken) =>
        {
            var command = new CreateOrderCommand(
                request.CustomerName,
                request.ProductSku,
                request.Quantity,
                request.UnitPrice);

            var result = await service.CreateAsync(command, cancellationToken);

            return result.ToHttpResult(
                order => Results.Created($"/orders/{order.Id}", order.ToResponse()),
                conflictTitle: "The order could not be created");
        })
        .WithName("CreateOrder");

        return app;
    }
}
