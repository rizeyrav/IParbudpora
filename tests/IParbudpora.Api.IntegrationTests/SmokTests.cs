using IParbudpora.Api.Configuration;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Xunit;

public sealed class SmokeTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public void Host_starts_and_binds_application_options()
    {
        var options = factory.Services
            .GetRequiredService<IOptions<ApplicationOptions>>().Value;

        Assert.Equal("IParbudpora", options.Name);
    }
}