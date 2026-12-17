using Catalog.Api.Contracts;
using Catalog.Api.Http;
using Catalog.Application.Products;

namespace Catalog.Api.Endpoints;

/// <summary>
/// HTTP in, HTTP out. Every endpoint does the same three things: turn the request
/// into a command, call one use case, and turn the result into a response.
/// </summary>
internal static class ProductEndpoints
{
    public static IEndpointRouteBuilder MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var products = app.MapGroup("/products");

        products.MapGet("/", async (IProductService service, CancellationToken cancellationToken) =>
        {
            var all = await service.ListAsync(cancellationToken);
            return Results.Ok(all.Select(product => product.ToResponse()).ToList());
        })
        .WithName("ListProducts");

        products.MapGet("/{id:int}", async (int id, IProductService service, CancellationToken cancellationToken) =>
        {
            var product = await service.GetAsync(id, cancellationToken);
            return product is null ? Results.NotFound() : Results.Ok(product.ToResponse());
        })
        .WithName("GetProduct");

        products.MapPost("/", async (
            CreateProductRequest request,
            IProductService service,
            CancellationToken cancellationToken) =>
        {
            var command = new CreateProductCommand(
                request.Sku,
                request.Name,
                request.Category,
                request.Price,
                request.Stock);

            var result = await service.CreateAsync(command, cancellationToken);

            return result.ToHttpResult(
                product => Results.Created($"/products/{product.Id}", product.ToResponse()),
                conflictTitle: "The product could not be created");
        })
        .WithName("CreateProduct");

        return app;
    }
}
