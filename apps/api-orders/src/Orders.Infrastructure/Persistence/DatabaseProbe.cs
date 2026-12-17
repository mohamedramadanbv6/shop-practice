using Orders.Application.Abstractions;

namespace Orders.Infrastructure.Persistence;

internal sealed class DatabaseProbe(OrdersDbContext db) : IDatabaseProbe
{
    public Task<bool> CanConnectAsync(CancellationToken cancellationToken) =>
        db.Database.CanConnectAsync(cancellationToken);
}
