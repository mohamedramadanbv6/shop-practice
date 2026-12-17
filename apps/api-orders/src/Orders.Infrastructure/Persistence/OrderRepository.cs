using Microsoft.EntityFrameworkCore;
using Orders.Application.Abstractions;
using Orders.Application.Orders;
using Orders.Domain;

namespace Orders.Infrastructure.Persistence;

/// <summary>
/// Reads are loaded and mapped in memory rather than projected in SQL, because
/// the DTO computes the total and names the status: two things a SQL projection
/// cannot translate. The table is small; the moment it is not, project the raw
/// columns in SQL and build the DTO from them.
/// </summary>
internal sealed class OrderRepository(OrdersDbContext db) : IOrderRepository
{
    public async Task<IReadOnlyList<OrderDto>> ListAsync(CancellationToken cancellationToken)
    {
        var orders = await db.Orders
            .AsNoTracking()
            .OrderByDescending(order => order.Id)
            .ToListAsync(cancellationToken);

        return orders.Select(OrderDto.From).ToList();
    }

    public async Task<OrderDto?> FindAsync(int id, CancellationToken cancellationToken)
    {
        var order = await db.Orders
            .AsNoTracking()
            .FirstOrDefaultAsync(candidate => candidate.Id == id, cancellationToken);

        return order is null ? null : OrderDto.From(order);
    }

    public async Task AddAsync(Order order, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);

        db.Orders.Add(order);
        await db.SaveChangesAsync(cancellationToken);
    }
}
