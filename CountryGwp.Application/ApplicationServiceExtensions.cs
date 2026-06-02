using CountryGwp.Application.Services;
using CountryGwp.Domain.Configuration;
using CountryGwp.Domain.Interfaces.Services;
using CountryGwp.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CountryGwp.Application;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection RegisterApplicationServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.RegisterInfrastructureServices();

        services.Configure<GwpOptions>(configuration.GetSection(GwpOptions.SectionName));
        services.AddMemoryCache();

        services.AddScoped<IGwpService, GwpService>();

        return services;
    }
}
