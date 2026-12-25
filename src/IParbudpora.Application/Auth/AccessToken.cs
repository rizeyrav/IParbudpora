namespace IParbudpora.Application.Auth;

public sealed record AccessToken(String Value, DateTime ExpiresAtUtc);