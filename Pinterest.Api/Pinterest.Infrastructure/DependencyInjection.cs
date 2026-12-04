using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pinterest.Application.Weather;
using Pinterest.Infrastructure.Weather;

namespace Pinterest.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton<IWeatherForecastProvider, RandomWeatherForecastProvider>();
            return services;
        }
    }
}
