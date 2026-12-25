namespace IParbudpora.Application.Auth;

public sealed record LoginResult(
    int UserId,
    Guid PegawaiId,
    string AccessToken,
    DateTime ExpiresAtUtc,
    IReadOnlyCollection<int> SkemaIds);
