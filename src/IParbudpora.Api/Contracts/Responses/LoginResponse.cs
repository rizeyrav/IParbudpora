namespace IParbudpora.Api.Contracts.Responses;

public sealed record LoginResponse
(
    int UserId,
    Guid PegawaiId,
    string AccessToken,
    DateTime ExpiresAtUtc,
    IReadOnlyCollection<int> SkemaIds
);