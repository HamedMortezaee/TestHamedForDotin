namespace ConcurrentInventoryDotnet9.Models;

public sealed record CreateOrderResult(
    CreateOrderStatus Status,
    OrderDto? Order = null);