using IParbudpora.Domain.Auth;

namespace IParbudpora.Application.Auth;

/// <summary>
/// Abstraksi penerbitan access token. Application tidak bergantung pada implementasi JWT.
/// </summary>
public interface IAccessTokenProvider
{
    Task<AccessToken> CreateAsync(User user, CancellationToken cancellationToken = default);
}
