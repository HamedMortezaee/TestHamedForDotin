namespace ConcurrentInventoryDotnet9.Models;

public enum CreateOrderStatus
{
    Unknown,
    Success,
    InvalidProductId,
    InvalidQuantity,
    ProductNotFound,
    InsufficientStock
}