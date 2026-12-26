using Microsoft.AspNetCore.Authorization;

namespace IParbudpora.Api.Authorization;

public sealed record SkemaRequirement(int SkemaId) : IAuthorizationRequirement;
