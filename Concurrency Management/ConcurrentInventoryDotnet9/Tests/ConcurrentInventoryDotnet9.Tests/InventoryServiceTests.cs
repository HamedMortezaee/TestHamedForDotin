using ConcurrentInventoryDotnet9.Models;
using ConcurrentInventoryDotnet9.Services;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

public class InventoryServiceTests
{
    [Fact]
    public async Task ConcurrentOrders_ShouldNotOversell()
    {
        using var service = new InventoryService(NullLogger<InventoryService>.Instance);
        var start = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

        var tasks = Enumerable.Range(0, 200)
            .Select(async _ =>
            {
                await start.Task;
                return await service.CreateOrderAsync(new CreateOrderRequest(1, 1));
            })
            .ToArray();

        start.SetResult();
        var results = await Task.WhenAll(tasks);
        var products = await service.GetProductsAsync();
        var orders = (await service.GetOrdersAsync()).ToArray();
        var product = Assert.Single(products, x => x.Id == 1);

        Assert.Equal(100, results.Count(x => x.Status == CreateOrderStatus.Success));
        Assert.Equal(100, results.Count(x => x.Status == CreateOrderStatus.InsufficientStock));
        Assert.Equal(0, product.Stock);
        Assert.Equal(100, orders.Length);
        Assert.Equal(100, orders.Sum(x => x.Quantity));
    }
    [Fact]
    public async Task CancelledRequest_ShouldNotChangeState()
    {
        using var service = new InventoryService(
            NullLogger<InventoryService>.Instance);

        using var cts = new CancellationTokenSource();

        cts.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => service.CreateOrderAsync(
                new CreateOrderRequest(1, 10),
                cts.Token));

        var products = await service.GetProductsAsync();

        var orders = await service.GetOrdersAsync();

        Assert.Equal(
            100,
            products.Single(x => x.Id == 1).Stock);

        Assert.Empty(orders);

        var nextOrder = await service.CreateOrderAsync(
            new CreateOrderRequest(1, 1));

        Assert.Equal(
            CreateOrderStatus.Success,
            nextOrder.Status);
    }
}