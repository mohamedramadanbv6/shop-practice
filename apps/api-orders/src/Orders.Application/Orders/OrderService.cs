using Orders.Application.Abstractions;
using Orders.Application.Common;
using Orders.Domain;

namespace Orders.Application.Orders;

/// <summary>
/// The order use case: check the shape of the request, build the entity, save it.
/// No HTTP and no database type appears here, which is why these rules can be
/// tested without a server.
/// </summary>
public sealed class OrderService(IOrderRepository orders, TimeProvider clock) : IOrderService
{
    public Task<IReadOnlyList<OrderDto>> ListAsync(CancellationToken cancellationToken) =>
        orders.ListAsync(cancellationToken);

    public Task<OrderDto?> GetAsync(int id, CancellationToken cancellationToken) =>
        orders.FindAsync(id, cancellationToken);

    public async Task<Result<OrderDto>> CreateAsync(CreateOrderCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        var errors = OrderValidation.Validate(command);
        if (errors.Count > 0)
        {
            return Result.Invalid<OrderDto>(errors);
        }

        var order = new Order
        {
            CustomerName = command.CustomerName!.Trim(),
            // SKUs are written in one case everywhere, so two orders for the same
            // product cannot end up under two spellings.
            ProductSku = command.ProductSku!.Trim().ToUpperInvariant(),
            Quantity = command.Quantity,
            UnitPrice = command.UnitPrice,
            Status = OrderStatus.Pending,
            CreatedAt = clock.GetUtcNow().UtcDateTime,
        };

        await orders.AddAsync(order, cancellationToken);

        return Result.Success(OrderDto.From(order));
    }
}
