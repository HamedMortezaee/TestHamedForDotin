namespace ConcurrentInventoryDotnet9.Models;

public class Order
{
    public Guid Id { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public DateTime CreatedAt { get; set; }
}

public readonly record struct OrderDto(Guid Id, int ProductId, int Quantity, DateTime CreatedAt);