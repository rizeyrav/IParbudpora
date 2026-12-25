using IParbudpora.Application.Auth;
using IParbudpora.Application.Common.Abstractions;
using IParbudpora.Infrastructure.Persistence.Connections;
using IParbudpora.Infrastructure.Persistence.Repositories;
using IParbudpora.Infrastructure.Security;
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
                "Koneksi database belum dikonfigurasi pada ConnectionStrings:DefaultConnection.");

        var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
        var dataSource = dataSourceBuilder.Build();

        services.AddSingleton(dataSource);
        services.AddSingleton<IDbConnectionFactory, DbConnectionFactory>();

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddSingleton<IPasswordVerifier, Pbkdf2PasswordVerifier>();
        services.AddSingleton<IAccessTokenProvider, JwtAccessTokenProvider>();

        return services;
    }
}