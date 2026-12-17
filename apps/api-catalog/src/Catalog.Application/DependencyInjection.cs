using Catalog.Application.Products;
using Microsoft.Extensions.DependencyInjection;

namespace Catalog.Application;

/// <summary>Registers the use cases. The API calls this one line and knows nothing else about them.</summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddScoped<IProductService, ProductService>();

        return services;
    }
}
