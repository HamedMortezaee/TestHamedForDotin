using ConcurrentInventoryDotnet9.Models;

namespace ConcurrentInventoryDotnet9.Services;

public class InventoryService : IDisposable
{
    private readonly ILogger<InventoryService> _logger;

    public InventoryService(ILogger<InventoryService> logger)
    {
        _logger = logger;
    }

    private readonly List<Product> _products =
    [
        new Product
        {
            Id = 1,
            Name = "Laptop",
            Stock = 100
        },
        new Product
        {
            Id = 2,
            Name = "Monitor",
            Stock = 50
        }
    ];

    private readonly SemaphoreSlim _semaphore = new(1, 1);

    private readonly List<Order> _orders = [];

    public async Task<IEnumerable<ProductDto>> GetProductsAsync(CancellationToken cancellationToken = default)
    {
        await _semaphore.WaitAsync(cancellationToken);
        try
        {
            var productDto = _products.Select(x => new ProductDto(x.Id, x.Name, x.Stock)).ToList();
            return productDto;
        }
        finally 
        {
            _semaphore.Release();
        }
    }

    public async Task<IEnumerable<OrderDto>> GetOrdersAsync(CancellationToken cancellationToken = default)
    {
        await _semaphore.WaitAsync(cancellationToken);
        try
        {
            var orderDto = _orders.Select(x => new OrderDto(x.Id, x.ProductId, x.Quantity, x.CreatedAt)).ToList();
            return orderDto;
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<CreateOrderResult> CreateOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken = default)
    {
        if (request.ProductId <= 0)
        {
            return new CreateOrderResult(CreateOrderStatus.InvalidProductId);
        }

        if (request.Quantity <= 0)
        {
            return new CreateOrderResult(CreateOrderStatus.InvalidQuantity);
        }


        await _semaphore.WaitAsync(cancellationToken);

        try
        {
            var product = _products.FirstOrDefault(
            x => x.Id == request.ProductId);

            if (product is null)
                return new CreateOrderResult(CreateOrderStatus.ProductNotFound);

            if (product.Stock < request.Quantity)
            {
                _logger.LogInformation("Order rejected for product {ProductId}. Requested: {Quantity}. Available: {Stock}",
                    request.ProductId, request.Quantity, product.Stock);

                return new CreateOrderResult(CreateOrderStatus.InsufficientStock);
            }

            var order = new Order
            {
                Id = Guid.NewGuid(),
                ProductId = request.ProductId,
                Quantity = request.Quantity,
                CreatedAt = DateTime.UtcNow
            };

            var newStock = product.Stock - request.Quantity;

            var orderDto = new OrderDto(order.Id, order.ProductId, order.Quantity, order.CreatedAt);
            var resultCreateOrder = new CreateOrderResult(CreateOrderStatus.Success, orderDto);

            cancellationToken.ThrowIfCancellationRequested();

            _orders.Add(order);

            product.Stock  = newStock;

            return resultCreateOrder;
        }
        finally 
        {
            _semaphore.Release();
        }
        
    }

    public void Dispose()
    {
        _semaphore.Dispose();
    }
}