using System.Globalization;

using IParbudpora.Application.Auth;
using IParbudpora.Application.Common.Abstractions;
using IParbudpora.Domain.Auth;
using IParbudpora.Domain.Kepegawaian;

using Npgsql;
using NpgsqlTypes;

namespace IParbudpora.Infrastructure.Persistence.Repositories;

public sealed class UserRepository : IUserRepository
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

    public UserRepository(IDbConnectionFactory connectionFactory)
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

        await using var command = connection.CreateCommand();
        command.CommandText = FindByNipSql;
        command.Parameters.Add(
            new NpgsqlParameter("nip", NpgsqlDbType.Varchar) { Value = nip.Value });

        var skemaIds = new List<int>();
        int? userId = null;
        Guid pegawaiId = Guid.Empty;
        string? passwordHash = null;

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            userId ??= reader.GetInt32(0);
            pegawaiId = reader.GetGuid(1);

            if (passwordHash is null && !reader.IsDBNull(2))
                passwordHash = reader.GetString(2);

            if (!reader.IsDBNull(3))
                skemaIds.Add(reader.GetInt32(3));
        }

        if (userId is null)
            return null;

        return User.Reconstitute(userId.Value, pegawaiId, passwordHash, skemaIds);
    }

    public async Task AddAsync(
        User user,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(user);

        await using var connection =
            await _connectionFactory.CreateConnectionAsync(cancellationToken);
        await using var transaction =
            await connection.BeginTransactionAsync(cancellationToken);

        await using var insertUser = connection.CreateCommand();
        insertUser.Transaction = transaction;
        insertUser.CommandText = """
            INSERT INTO auth."user" (pegawai_id, password_hash)
            VALUES (@pegawai_id, @password_hash)
            RETURNING id;
            """;
        insertUser.Parameters.Add(
            new NpgsqlParameter("pegawai_id", NpgsqlDbType.Uuid) { Value = user.PegawaiId });
        insertUser.Parameters.Add(
            new NpgsqlParameter("password_hash", NpgsqlDbType.Text) { Value = user.PasswordHash });

        var generatedUserId = Convert.ToInt32(
            await insertUser.ExecuteScalarAsync(cancellationToken),
            CultureInfo.InvariantCulture);

        var skemaIds = user.Skema
            .Select(item => item.SkemaId)
            .Distinct()
            .ToArray();

        if (skemaIds.Length > 0)
        {
            await using var insertSkema = connection.CreateCommand();
            insertSkema.Transaction = transaction;
            insertSkema.CommandText = """
                INSERT INTO auth.user_skema (user_id, skema_id)
                SELECT @user_id, skema_id
                FROM unnest(@skema_ids) AS skema(skema_id)
                ON CONFLICT (user_id, skema_id) DO NOTHING;
                """;
            insertSkema.Parameters.Add(
                new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = generatedUserId });
            insertSkema.Parameters.Add(
                new NpgsqlParameter("skema_ids", NpgsqlDbType.Array | NpgsqlDbType.Integer)
                {
                    Value = skemaIds
                });

            await insertSkema.ExecuteNonQueryAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
    }
}