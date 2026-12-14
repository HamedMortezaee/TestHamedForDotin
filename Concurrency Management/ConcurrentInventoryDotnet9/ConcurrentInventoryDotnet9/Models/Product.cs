namespace ConcurrentInventoryDotnet9.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Stock { get; set; }
}

public readonly record struct ProductDto(int Id, string Name, int Stock);