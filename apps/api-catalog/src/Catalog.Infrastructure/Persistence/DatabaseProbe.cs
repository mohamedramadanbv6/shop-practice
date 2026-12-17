using Catalog.Application.Abstractions;

namespace Catalog.Infrastructure.Persistence;

internal sealed class DatabaseProbe(CatalogDbContext db) : IDatabaseProbe
{
    public Task<bool> CanConnectAsync(CancellationToken cancellationToken) =>
        db.Database.CanConnectAsync(cancellationToken);
}
