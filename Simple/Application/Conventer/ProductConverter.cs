using Simple.Application.DTOs;
using Simple.Application.Services;
using Simple.Domain.Entities;

namespace Simple.Application.Conventer;

internal static class ProductConverter
{
    public static Product ToEntity(this CreateProductRequest requestDto)
    {
        return new Product
        {
            Name = requestDto.Name,
            Price = requestDto.Price,
            CategoryId = requestDto.CategoryId,
        };
    }
    
    public static Product ToEntity(this UpdateProductRequest requestUpdate)
    {
        return new Product
        {
            Name = requestUpdate.Name,
            Price = requestUpdate.Price,
            CategoryId = requestUpdate.CategoryId,
        };
    }
    public static ProductResponse ToRespons(this Product product )
    {
        return new ProductResponse
        {
            Name = product.Name,
            Price = product.Price,
            CatergoryName = product.Category?.Name?? "N/A",
        };
    }

    public static IServiceCollection AddProductService(this IServiceCollection services)
    {
         services.AddScoped<IProductService, ProductService>();

        return services;
    }
    
}
