using System.Data.Common;

using IParbudpora.Application.Common.Abstractions;

using Npgsql;

namespace IParbudpora.Infrastructure.Persistence.Connections;

public sealed class DbConnectionFactory : IDbConnectionFactory
{
    // mengelola konfigurasi koneksi dan connection pooling
    private readonly NpgsqlDataSource _dataSource;
    public DbConnectionFactory(NpgsqlDataSource dataSource)
    {
       _dataSource = dataSource;
    }
    public async ValueTask<DbConnection> CreateConnectionAsync(
        CancellationToken cancellationToken = default
    )
    {
        return await _dataSource.OpenConnectionAsync(cancellationToken);
    }
}