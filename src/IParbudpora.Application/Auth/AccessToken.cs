namespace IParbudpora.Application.Auth;

/// <summary>
/// Hasil penerbitan access token dari penyedia token.
/// </summary>
public sealed record AccessToken(string Value, DateTime ExpiresAtUtc);
