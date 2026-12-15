using System.Net;
using Xunit;

namespace Polestar.IntegrationTests;

public sealed class HealthEndpointTests(PolestarApiFactory factory) : IClassFixture<PolestarApiFactory>
{
    [Fact]
    public async Task GetHealth_ReturnsOk()
    {
        using var client = factory.CreateClient();
        var response = await client.GetAsync("/api/health");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
