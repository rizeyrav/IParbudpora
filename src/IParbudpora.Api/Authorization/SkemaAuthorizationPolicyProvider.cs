using System.Globalization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace IParbudpora.Api.Authorization;

public sealed class SkemaAuthorizationPolicyProvider : IAuthorizationPolicyProvider
{
    private const string PolicyPrefix = "Skema:";
    private readonly DefaultAuthorizationPolicyProvider _fallbackPolicyProvider;

    public SkemaAuthorizationPolicyProvider(IOptions<AuthorizationOptions> options)
    {
        _fallbackPolicyProvider = new DefaultAuthorizationPolicyProvider(options);
    }

    public Task<AuthorizationPolicy> GetDefaultPolicyAsync() =>
        _fallbackPolicyProvider.GetDefaultPolicyAsync();

    public Task<AuthorizationPolicy?> GetFallbackPolicyAsync() =>
        _fallbackPolicyProvider.GetFallbackPolicyAsync();

    public Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        if (!policyName.StartsWith(PolicyPrefix, StringComparison.OrdinalIgnoreCase))
            return _fallbackPolicyProvider.GetPolicyAsync(policyName);

        var value = policyName[PolicyPrefix.Length..];
        if (!int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var skemaId)
            || skemaId <= 0)
        {
            return Task.FromResult<AuthorizationPolicy?>(null);
        }

        var policy = new AuthorizationPolicyBuilder(JwtBearerDefaults.AuthenticationScheme)
            .RequireAuthenticatedUser()
            .AddRequirements(new SkemaRequirement(skemaId))
            .Build();

        return Task.FromResult<AuthorizationPolicy?>(policy);
    }
}
