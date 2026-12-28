namespace Domain.Orders;

public class Order
{
    private readonly List<OrderLine> _lines = [];

    public Guid Id { get; private set; }
    public bool IsCancelled { get; private set; }

    public IReadOnlyCollection<OrderLine> Lines => _lines.AsReadOnly();
    public void Cancel(DateTimeOffset cancelledAt)
    {
        if (IsCancelled)
            throw new InvalidOperationException("La orden ya se encuentra cancelada.");

        IsCancelled = true;
    }

    //public void AddLine(ProductId productId, int quantity, decimal unitPrice)
    //{
    //    if (Status == OrderStatus.Cancelled)
    //        throw new InvalidOperationException(
    //            "No se pueden añadir líneas a un pedido cancelado.");

    //    if (quantity <= 0)
    //        throw new ArgumentOutOfRangeException(nameof(quantity));

    //    _lines.Add(new OrderLine(productId, quantity, unitPrice));
    //}


}
