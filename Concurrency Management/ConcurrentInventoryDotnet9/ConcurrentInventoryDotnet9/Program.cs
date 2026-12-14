using ConcurrentInventoryDotnet9.Models;
using ConcurrentInventoryDotnet9.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<InventoryService>();

builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();

app.MapGet("/products",
    async (InventoryService service, CancellationToken cancellationToken) =>
    {
        var products = await service.GetProductsAsync(cancellationToken);
        return Results.Ok(products);
    });

app.MapGet("/orders",
    async (InventoryService service, CancellationToken cancellationToken) =>
    {
        var orders = await service.GetOrdersAsync(cancellationToken);

        return Results.Ok(orders);
    });

app.MapPost("/orders",
    async (
        CreateOrderRequest request,
        InventoryService service,
        CancellationToken cancellationToken) =>

    {
        var resultCreateOrder = await service.CreateOrderAsync(request, cancellationToken);

        return resultCreateOrder.Status switch
        {
            CreateOrderStatus.Success =>
                Results.Json(resultCreateOrder.Order, statusCode: 201),

            CreateOrderStatus.InvalidProductId =>
                Results.Problem(statusCode: 400, title: "Invalid Product Id"),

            CreateOrderStatus.InvalidQuantity =>
                Results.Problem(statusCode: 400, title: "Invalid Quantity"),

            CreateOrderStatus.ProductNotFound =>
                Results.Problem(statusCode: 404, title: "Product Not Found"),

            CreateOrderStatus.InsufficientStock =>
               Results.Problem(statusCode: 409, title: "Insufficient Stock ", detail: "The requested quantity exceeds available stock."),

            _ => Results.Problem(statusCode: 500)
        };
    });

app.Run();