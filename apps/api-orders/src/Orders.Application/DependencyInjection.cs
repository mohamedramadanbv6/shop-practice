using Microsoft.Extensions.DependencyInjection;
using Orders.Application.Orders;

namespace Orders.Application;

/// <summary>Registers the use cases. The API calls this one line and knows nothing else about them.</summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddScoped<IOrderService, OrderService>();

        return services;
    }
}
