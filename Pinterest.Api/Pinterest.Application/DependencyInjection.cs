using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Pinterest.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddMediatR(config =>
            {
                // Registers every IRequestHandler (ICommandHandler, IQueryHandler) in this assembly.
                config.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);

                // Key from user-secrets or appsettings; MediatR also reads the MEDIATR_LICENSE_KEY env variable.
                config.LicenseKeyFactory = provider => provider.GetService<IConfiguration>()?["MediatR:LicenseKey"];
            });
            return services;
        }
    }
}
