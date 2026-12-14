using System.Globalization;
using LocalizationManagementDotnet9.Dtos;
using LocalizationManagementDotnet9.Models;

namespace LocalizationManagementDotnet9.Mappings;

public static class ProductMapper
{
    public static ProductDto ToDto(Product product)
    {
        var culture = CultureInfo.CurrentCulture;

        return new ProductDto(
            Id: product.Id,
            Name: product.Name,
            Price: product.Price,
            FormattedPrice: product.Price.ToString("N2", culture),
            CreatedAt: product.CreatedAt,
            FormattedCreatedAt: product.CreatedAt.ToString("d", culture)
        );
    }
}