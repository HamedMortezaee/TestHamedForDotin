namespace LocalizationManagementDotnet9.Models;

public class CreateProductRequest
{
    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }
}