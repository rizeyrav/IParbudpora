using IParbudpora.Application.Auth;
using IParbudpora.Application.Common.Abstractions;
using IParbudpora.Domain.Auth;
using IParbudpora.Domain.Kepegawaian;
using Npgsql;
using NpgsqlTypes;

namespace IParbudpora.Infrastructure.Auth;

public sealed class PostgresUserRepository : IUserRepository
{
    private const string FindByNipSql = """
        SELECT
            u.id,
            u.pegawai_id,
            u.password_hash,
            us.skema_id
        FROM auth."user" AS u
        INNER JOIN kepegawaian.pegawai AS p
            ON p.id = u.pegawai_id
        LEFT JOIN auth.user_skema AS us
            ON us.user_id = u.id
        WHERE p.nip = @nip
        ORDER BY us.skema_id;
        """;

    private readonly IDbConnectionFactory _connectionFactory;

    public PostgresUserRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<User?> GetByNipAsync(
        Nip nip,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(nip);

        await using var connection =
            await _connectionFactory.CreateConnectionAsync(cancellationToken);

        await using var command = new NpgsqlCommand(FindByNipSql, (NpgsqlConnection)connection);
        command.Parameters.Add("nip", NpgsqlDbType.Varchar, 18).Value = nip.Value;

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        int? userId = null;
        Guid pegawaiId = Guid.Empty;
        string passwordHash = string.Empty;
        var skemaIds = new List<int>();

        while (await reader.ReadAsync(cancellationToken))
        {
            if (userId is null)
            {
                userId = reader.GetInt32(reader.GetOrdinal("id"));
                pegawaiId = reader.GetGuid(reader.GetOrdinal("pegawai_id"));

                var passwordHashOrdinal = reader.GetOrdinal("password_hash");
                passwordHash = reader.IsDBNull(passwordHashOrdinal)
                    ? string.Empty
                    : reader.GetString(passwordHashOrdinal);
            }

            var skemaIdOrdinal = reader.GetOrdinal("skema_id");
            if (!reader.IsDBNull(skemaIdOrdinal))
            {
                var skemaId = reader.GetInt32(skemaIdOrdinal);
                if (!skemaIds.Contains(skemaId))
                    skemaIds.Add(skemaId);
            }
        }

        if (userId is null)
            return null;

        return User.Reconstitute(userId.Value, pegawaiId, passwordHash, skemaIds);
    }
}
