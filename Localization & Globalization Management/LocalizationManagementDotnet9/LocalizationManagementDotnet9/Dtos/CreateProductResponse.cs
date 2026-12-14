namespace LocalizationManagementDotnet9.Dtos;

public sealed record CreateProductResponse(
    string Message,
    ProductDto Product);