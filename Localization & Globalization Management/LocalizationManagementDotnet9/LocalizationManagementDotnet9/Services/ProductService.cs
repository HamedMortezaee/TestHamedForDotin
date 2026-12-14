using LocalizationManagementDotnet9.Common;
using LocalizationManagementDotnet9.Models;

namespace LocalizationManagementDotnet9.Services;

public class ProductService
{
    private readonly List<Product> _products =
    [
        new Product
        {
            Id = 1,
            Name = "Laptop",
            Price = 1250.75m,
            CreatedAt = new DateTime(
                2026, 12, 1, 10, 30, 0,
                DateTimeKind.Utc)
        },
        new Product
        {
            Id = 2,
            Name = "Monitor",
            Price = 350.50m,
            CreatedAt = new DateTime(
                2026, 12, 5, 12, 45, 0,
                DateTimeKind.Utc)
        }
    ];

    public IEnumerable<Product> GetProducts()
    {
        return _products;
    }

    public Product? GetProduct(int id)
    {
        return _products.FirstOrDefault(x => x.Id == id);
    }

    public Result<Product> CreateProduct(
    CreateProductRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result<Product>.Failure(
                ErrorCodes.ProductNameRequired);
        }

        if (request.Price <= 0)
        {
            return Result<Product>.Failure(
                ErrorCodes.ProductPriceInvalid);
        }

        var product = new Product
        {
            Id = _products.Max(x => x.Id) + 1,
            Name = request.Name,
            Price = request.Price,
            CreatedAt = DateTime.UtcNow
        };

        _products.Add(product);

        return Result<Product>.Success(product);
    }
}