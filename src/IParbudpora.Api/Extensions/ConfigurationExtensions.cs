
using IParbudpora.Api.Configuration;

namespace IParbudpora.Api.Extensions;

public static class ConfigurationExtensions
{
    public static IServiceCollection AddApplicationConfiguration(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<ApplicationOptions>(
            configuration.GetSection(ApplicationOptions.SectionName));

        return services;
    }
}
