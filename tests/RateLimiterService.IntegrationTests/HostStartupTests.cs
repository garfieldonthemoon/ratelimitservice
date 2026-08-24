using System.Net;

namespace RateLimiterService.IntegrationTests;

public sealed class HostStartupTests : IClassFixture<ApiWebApplicationFactory>
{
    private readonly HttpClient _client;

    public HostStartupTests(ApiWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Host_starts_without_a_public_endpoint()
    {
        var response = await _client.GetAsync("/");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
