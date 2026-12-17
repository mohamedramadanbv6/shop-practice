using Catalog.Application.Abstractions;
using Catalog.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Catalog.Infrastructure;

/// <summary>
/// Registers the database and the repository implementation. This is the only
/// file that mentions Entity Framework and SQLite to the rest of the application.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        // The connection string comes from configuration, so Render can point the
        // same image at a different database file without a rebuild. On the free
        // plan the disk is thrown away on every deploy; see docs/design-ar.md.
        var connectionString = configuration.GetConnectionString("Default") ?? "Data Source=catalog.db";

        services.AddDbContext<CatalogDbContext>(options => options.UseSqlite(connectionString));
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IDatabaseProbe, DatabaseProbe>();

        return services;
    }

    /// <summary>
    /// Creates the schema on startup so <c>dotnet run</c> works on a clean machine.
    /// A service that keeps real data would run EF Core migrations here instead.
    /// </summary>
    public static async Task InitializeDatabaseAsync(
        this IServiceProvider services,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(services);

        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
        await db.Database.EnsureCreatedAsync(cancellationToken);
    }
}
