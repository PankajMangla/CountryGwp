using CountryGwp.Domain.Interfaces.Repositories;
using CountryGwp.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace CountryGwp.Infrastructure;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection RegisterInfrastructureServices(this IServiceCollection services)
    {
        // Stateless (reads the CSV per call), so a singleton is fine to share.
        services.AddSingleton<IGwpRepository, GwpRepository>();

        return services;
    }
}
