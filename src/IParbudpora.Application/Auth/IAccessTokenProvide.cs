using IParbudpora.Domain.Auth;

namespace IParbudpora.Application.Auth;

public interface IAccessTokenProvider
{
    Task<AccessToken> CreateAsync(User user, CancellationToken cancellationToken = default);
}