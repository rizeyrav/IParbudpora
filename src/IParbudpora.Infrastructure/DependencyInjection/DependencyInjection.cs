using System.Text;
using IParbudpora.Application.Auth;
using IParbudpora.Application.Common.Abstractions;
using IParbudpora.Infrastructure.Auth;
using IParbudpora.Infrastructure.Persistence.Connections;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace IParbudpora.Infrastructure.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException(
                "ConnectionStrings:DefaultConnection belum dikonfigurasi.");

        var dataSource = NpgsqlDataSource.Create(connectionString);

        services.AddSingleton(dataSource);
        services.AddSingleton<IDbConnectionFactory, DbConnectionFactory>();

        services.AddScoped<IUserRepository, PostgresUserRepository>();
        services.AddSingleton<IPasswordVerifier, IdentityPasswordVerifier>();
        services.AddScoped<IAccessTokenProvider, JwtAccessTokenProvider>();

        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .Validate(options =>
                !string.IsNullOrWhiteSpace(options.Issuer) &&
                !string.IsNullOrWhiteSpace(options.Audience) &&
                !string.IsNullOrWhiteSpace(options.SecretKey) &&
                Encoding.UTF8.GetByteCount(options.SecretKey) >= 32 &&
                options.AccessTokenMinutes is > 0 and <= 1440,
                "Konfigurasi JWT tidak valid. SecretKey minimal 32 byte dan masa berlaku token 1-1440 menit.")
            .ValidateOnStart();

        return services;
    }
}