using Orders.Application.Abstractions;
using Orders.Application.Orders;
using Orders.Domain;

namespace Orders.Application.Tests;

/// <summary>
/// An in-memory order store. It exists so the use cases can be tested without a
/// database, a server or a container: that is the point of keeping the rules in
/// the application layer.
/// </summary>
internal sealed class FakeOrderRepository : IOrderRepository
{
    private readonly List<Order> _orders = [];

    public Task<IReadOnlyList<OrderDto>> ListAsync(CancellationToken cancellationToken)
    {
        var found = _orders
            .OrderByDescending(order => order.Id)
            .Select(OrderDto.From)
            .ToList();

        return Task.FromResult<IReadOnlyList<OrderDto>>(found);
    }

    public Task<OrderDto?> FindAsync(int id, CancellationToken cancellationToken)
    {
        var order = _orders.FirstOrDefault(candidate => candidate.Id == id);
        return Task.FromResult(order is null ? null : OrderDto.From(order));
    }

    public Task AddAsync(Order order, CancellationToken cancellationToken)
    {
        order.Id = _orders.Count + 1;
        _orders.Add(order);
        return Task.CompletedTask;
    }
}
