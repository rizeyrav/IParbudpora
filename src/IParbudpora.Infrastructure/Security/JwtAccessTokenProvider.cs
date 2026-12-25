using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

using IParbudpora.Application.Auth;
using IParbudpora.Domain.Auth;

using Microsoft.Extensions.Configuration;

namespace IParbudpora.Infrastructure.Security;

public sealed class JwtAccessTokenProvider : IAccessTokenProvider
{
    private readonly string _issuer;
    private readonly string _audience;
    private readonly byte[] _signingKey;
    private readonly int _accessTokenMinutes;

    public JwtAccessTokenProvider(IConfiguration configuration)
    {
        var section = configuration.GetSection("Authentication:Jwt");

        _issuer = section["Issuer"]?.Trim()
            ?? throw new InvalidOperationException("Authentication:Jwt:Issuer belum dikonfigurasi.");
        _audience = section["Audience"]?.Trim()
            ?? throw new InvalidOperationException("Authentication:Jwt:Audience belum dikonfigurasi.");

        var signingKey = section["SigningKey"]
            ?? throw new InvalidOperationException("Authentication:Jwt:SigningKey belum dikonfigurasi.");

        if (string.IsNullOrWhiteSpace(_issuer) || string.IsNullOrWhiteSpace(_audience))
            throw new InvalidOperationException("JWT issuer dan audience tidak boleh kosong.");

        if (string.IsNullOrWhiteSpace(signingKey))
            throw new InvalidOperationException("JWT signing key tidak boleh kosong.");

        _signingKey = Encoding.UTF8.GetBytes(signingKey);
        if (_signingKey.Length < 32)
            throw new InvalidOperationException("JWT signing key minimal 32 byte untuk HS256.");

        var minutesValue = section["AccessTokenMinutes"];
        _accessTokenMinutes = string.IsNullOrWhiteSpace(minutesValue)
            ? 15
            : int.TryParse(minutesValue, NumberStyles.None, CultureInfo.InvariantCulture, out var minutes)
                ? minutes
                : throw new InvalidOperationException("Authentication:Jwt:AccessTokenMinutes harus berupa angka.");

        if (_accessTokenMinutes is < 5 or > 120)
            throw new InvalidOperationException("JWT access token harus memiliki masa berlaku 5 sampai 120 menit.");
    }

    public Task<AccessToken> CreateAsync(
        User user,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(user);
        cancellationToken.ThrowIfCancellationRequested();

        var now = DateTimeOffset.UtcNow;
        var expiresAt = now.AddMinutes(_accessTokenMinutes);

        var header = Base64UrlEncode(JsonSerializer.SerializeToUtf8Bytes(new
        {
            alg = "HS256",
            typ = "JWT"
        }));

        var payload = Base64UrlEncode(JsonSerializer.SerializeToUtf8Bytes(new
        {
            iss = _issuer,
            aud = _audience,
            sub = user.Id.ToString(CultureInfo.InvariantCulture),
            pegawai_id = user.PegawaiId,
            skema = user.Skema.Select(item => item.SkemaId).Distinct().ToArray(),
            iat = now.ToUnixTimeSeconds(),
            nbf = now.ToUnixTimeSeconds(),
            exp = expiresAt.ToUnixTimeSeconds(),
            jti = Guid.NewGuid().ToString("N")
        }));

        var unsignedToken = $"{header}.{payload}";
        using var hmac = new HMACSHA256(_signingKey);
        var signature = Base64UrlEncode(
            hmac.ComputeHash(Encoding.ASCII.GetBytes(unsignedToken)));

        var token = $"{unsignedToken}.{signature}";

        return Task.FromResult(new AccessToken(token, expiresAt.UtcDateTime));
    }

    private static string Base64UrlEncode(byte[] value) =>
        Convert.ToBase64String(value)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
}