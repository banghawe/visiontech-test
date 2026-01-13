using SimpleRestApi.DTOs;
using SimpleRestApi.Models;

namespace SimpleRestApi.Mappings;

public static class ProductMappings
{
    public static ProductDto ToDto(this Product product)
    {
        return new ProductDto(
            product.Id,
            product.Name,
            product.Description,
            product.Price,
            product.CreatedAt,
            product.UpdatedAt
        );
    }

    public static Product ToEntity(this CreateProductRequest request)
    {
        return new Product
        {
            Name = request.Name,
            Description = request.Description,
            Price = request.Price!.Value,
            CreatedAt = DateTime.UtcNow
        };
    }

    public static void UpdateFrom(this Product product, UpdateProductRequest request)
    {
        product.Name = request.Name;
        product.Description = request.Description;
        product.Price = request.Price!.Value;
        product.UpdatedAt = DateTime.UtcNow;
    }
}
