
using Application.Orders;
using Domain.Orders;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Orders;

public sealed class OrderRepository(AppDbContext dbContext)
    : IOrderRepository
{
    public Task<Order?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        return dbContext.Orders
            .Include(o => o.Lines)
            .SingleOrDefaultAsync(
                o => o.Id == id,
                cancellationToken);
    }

    public void Add(Order order)
    {
        dbContext.Orders.Add(order);
    }

    public Task<Order?> GetForCancellationAsync(Guid id, CancellationToken ct) =>
        dbContext.Orders.Include(o => o.Lines)
                 .SingleOrDefaultAsync(o => o.Id == id, ct);
}