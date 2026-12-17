using Orders.Application.Common;

namespace Orders.Application.Orders;

/// <summary>The order use cases. One interface, so the API depends on the contract and not on the class.</summary>
public interface IOrderService
{
    Task<IReadOnlyList<OrderDto>> ListAsync(CancellationToken cancellationToken);

    Task<OrderDto?> GetAsync(int id, CancellationToken cancellationToken);

    Task<Result<OrderDto>> CreateAsync(CreateOrderCommand command, CancellationToken cancellationToken);
}
