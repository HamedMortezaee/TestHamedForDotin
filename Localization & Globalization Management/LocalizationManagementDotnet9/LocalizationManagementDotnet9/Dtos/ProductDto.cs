namespace LocalizationManagementDotnet9.Dtos;

public sealed record ProductDto(
    int Id,
    string Name,
    decimal Price,
    string FormattedPrice,
    DateTime CreatedAt,
    string FormattedCreatedAt);