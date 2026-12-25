using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using IParbudpora.Application.Auth;
using IParbudpora.Domain.Auth;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace IParbudpora.Infrastructure.Auth;

public sealed class JwtAccessTokenProvider : IAccessTokenProvider
{
    private readonly JwtOptions _options;

    public JwtAccessTokenProvider(IOptions<JwtOptions> options)
    {
        _options = options.Value;
    }

    public Task<AccessToken> CreateAsync(
        User user,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(user);
        cancellationToken.ThrowIfCancellationRequested();

        var now = DateTime.UtcNow;
        var expiresAt = now.AddMinutes(_options.AccessTokenMinutes);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new("pegawai_id", user.PegawaiId.ToString())
        };

        claims.AddRange(user.Skema.Select(
            skema => new Claim("skema_id", skema.SkemaId.ToString())));

        var signingKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_options.SecretKey));

        var credentials = new SigningCredentials(
            signingKey,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            notBefore: now,
            expires: expiresAt,
            signingCredentials: credentials);

        var encodedToken = new JwtSecurityTokenHandler().WriteToken(token);

        return Task.FromResult(new AccessToken(encodedToken, expiresAt));
    }
}
