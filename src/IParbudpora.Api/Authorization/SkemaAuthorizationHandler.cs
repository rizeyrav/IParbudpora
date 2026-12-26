using System.Globalization;
using Microsoft.AspNetCore.Authorization;

namespace IParbudpora.Api.Authorization;

public sealed class SkemaAuthorizationHandler
    : AuthorizationHandler<SkemaRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        SkemaRequirement requirement)
    {
        var hasAccess = context.User
            .FindAll("skema_id")
            .Any(claim =>
                int.TryParse(
                    claim.Value,
                    NumberStyles.None,
                    CultureInfo.InvariantCulture,
                    out var skemaId) &&
                skemaId == requirement.SkemaId);

        if (hasAccess)
            context.Succeed(requirement);

        return Task.CompletedTask;
    }
}
