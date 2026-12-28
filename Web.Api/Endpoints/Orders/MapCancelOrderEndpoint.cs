using Application.Orders;
using Infrastructure.Persistence;

namespace Web.Api.Endpoints.Orders;

public static class CancelOrderEndpoint
{
    public static void MapCancelOrderEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/orders/{id:guid}/cancel", async (
            Guid id,
            IOrderRepository orders,
            AppDbContext db,
            CancellationToken ct) =>
        {
            // 1. Obtener el agregado a través del repositorio orientando la intención
            var order = await orders.GetForCancellationAsync(id, ct);
            if (order is null)
                return Results.NotFound(new { Message = $"Orden {id} no encontrada." });

            // 2. El dominio valida la regla de negocio
            order.Cancel(DateTimeOffset.UtcNow);

            // 3. El handler controla la transacción de escritura (Unit of Work)
            await db.SaveChangesAsync(ct);

            return Results.NoContent();
        });
    }
}
