using Simple.Application.Conventer;

namespace Simple.Application.Extension
{
    public static class AddDependencyInjection
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddProductService();
            services.AddCategoryServices();
            return services;
        }

    }
}
