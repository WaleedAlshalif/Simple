using Simple.Domain.Repository;
using Simple.Infastructure.Repositories;

namespace Simple.Infastructure.Extension;

public static class InfrastructureConfigurations
{

    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddProductRepository();
        services.AddCategoryRepository();
        return services;
    }

    private static IServiceCollection AddProductRepository(this IServiceCollection services)
    {
        services.AddScoped<IProductRepository, ProductRepository>();
        return services;
    }

    private static IServiceCollection AddCategoryRepository(this IServiceCollection services)
    {
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        return services;
    }
}
