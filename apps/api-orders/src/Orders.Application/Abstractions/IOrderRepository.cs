using Orders.Application.Orders;
using Orders.Domain;

namespace Orders.Application.Abstractions;

/// <summary>
/// What the application layer needs from order storage. The interface lives here
/// and the Entity Framework implementation lives in the infrastructure layer, so
/// the use cases can be tested with a fake and the database can be replaced
/// without touching them.
/// </summary>
public interface IOrderRepository
{
    Task<IReadOnlyList<OrderDto>> ListAsync(CancellationToken cancellationToken);

    Task<OrderDto?> FindAsync(int id, CancellationToken cancellationToken);

    Task AddAsync(Order order, CancellationToken cancellationToken);
}
