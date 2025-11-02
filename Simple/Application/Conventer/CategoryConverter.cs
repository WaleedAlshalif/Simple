using Simple.Application.DTOs;
using Simple.Application.Services;
using Simple.Domain.Entities;

namespace Simple.Application.Extension;

internal static class CategoryConverter
{
    public static Category ToEntity(this CreateCategoryRequest  requestDto)
    {
        return new Category
        {
           Name = requestDto.Name,

        };
    }

    public static CategoryResponse ToResponse(this Category category) 
    {
        return new CategoryResponse
        {
            Id = category.Id,
            Name = category.Name,

        };
    }

    public static IServiceCollection AddCategoryServices(this IServiceCollection services)
    {
        services.AddScoped<ICategoryService, CategoryService>();

        return services;
    }

}
