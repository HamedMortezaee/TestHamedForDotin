namespace ConcurrentInventoryDotnet9.Models;

public record CreateOrderRequest(
    int ProductId,
    int Quantity
);