
using Domain.Orders;

namespace Application.Orders;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken);

    void Add(Order order);

    // Recupera la orden junto con sus ítems requeridos para la regla de cancelación
    Task<Order?> GetForCancellationAsync(Guid id, CancellationToken ct);
}