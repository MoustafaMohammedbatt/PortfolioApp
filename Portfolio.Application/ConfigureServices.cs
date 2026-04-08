using Microsoft.Extensions.DependencyInjection;
namespace Portfolio.Application
{
    public static class ConfigureServices
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
           
            //services.AddScoped<ITransformationService, TransformationService>();
            return services;

        }
    }
}
