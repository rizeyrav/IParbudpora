using IParbudpora.Application.Auth;
using IParbudpora.Application.Common.Abstractions;
using IParbudpora.Domain.Auth;
using IParbudpora.Domain.Kepegawaian;
using Npgsql;
using NpgsqlTypes;

namespace IParbudpora.Infrastructure.Auth;

public sealed class PostgresUserRepository : IUserRepository
{
    private const string FindByNipSql = 
    """
       SELECT u.id, u.pegawai_id, u.password_hash, us.skema_id
       FROM auth."user" AS u
       INNER JOIN kepegawaian.pegawai AS p ON p.id = u.pegawai_id
       LEFT JOIN auth.user_skema AS us ON us.user_id = u.id
       WHERE p.nip = @nip
       ORDER BY us.skema_id;
    """;
    private readonly IDbConnectionFactory _connectionFactory;

    public PostgresUserRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }
    public async Task<User?> GetByNipAsync(Nip nip, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(nip);

        await using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
        await using var command  = connection.CreateCommand();
        command.CommandText = FindByNipSql;
        command.Parameters.Add(new NpgsqlParameter("nip", NpgsqlDbType.Varchar) { Value = nip.Value });

        var skemaIds = new List<int>();
        int? userId = null;
        Guid pegawaiId = Guid.Empty;
        string? passwordHash = null;
        

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            userId ??= reader.GetInt32(0);
            pegawaiId = reader.GetGuid(1);
            if(passwordHash is null && !reader.IsDBNull(2))
            {
                passwordHash = reader.GetString(2);
            }
            
            if(!reader.IsDBNull(3))
                skemaIds.Add(reader.GetInt32(3));
        }

        return userId is null ? null : User.Reconstitute(userId.Value, pegawaiId, passwordHash, skemaIds);
    }
}