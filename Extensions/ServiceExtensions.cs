using SmartShop.API.Services;

namespace SmartShop.API.Extensions
{
    public static class ServiceExtensions
    {
        public static IServiceCollection ApplicationServices(this IServiceCollection services) // This is the DI Container
        {
            services.AddScoped<IUserServices,FakeUserService>(); //The container stores this as a recipe — not an instance yet.
            return services;
        }
    }
}
