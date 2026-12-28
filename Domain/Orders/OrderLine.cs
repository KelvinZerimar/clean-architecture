namespace Domain.Orders;

public class OrderLine
{
    public Guid Id { get; set; }
    public string Product { get; set; } = string.Empty;
}
