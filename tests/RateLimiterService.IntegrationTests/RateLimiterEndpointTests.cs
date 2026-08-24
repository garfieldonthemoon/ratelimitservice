using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using RateLimiterService.Api.Endpoints;
using RateLimiterService.Core.RateLimiting;

namespace RateLimiterService.IntegrationTests;

public sealed class RateLimiterEndpointTests : IClassFixture<ApiWebApplicationFactory>
{
    private readonly ApiWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public RateLimiterEndpointTests(ApiWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Get_rate_limit_requires_client_id()
    {
        var response = await _client.GetAsync("/rate-limit");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Get_rate_limit_stores_the_request_timestamp_for_the_client()
    {
        var clientId = $"client-{Guid.NewGuid():N}";
        var before = DateTimeOffset.UtcNow;
        var response = await _client.GetAsync($"/rate-limit?clientId={clientId}");
        var after = DateTimeOffset.UtcNow;

        response.EnsureSuccessStatusCode();

        var payload = await response.Content.ReadFromJsonAsync<RateLimiterEndpoints.RateLimitResponse>();
        Assert.NotNull(payload);
        Assert.Equal(clientId, payload.ClientId);
        Assert.True(payload.IsAllowed);
        Assert.InRange(payload.RecordedAt, before.AddSeconds(-1), after.AddSeconds(1));

        var store = _factory.Services.GetRequiredService<IRateLimitStore>();
        var timestamps = await store.GetAttemptTimestampsAsync(new RateLimitKey(clientId));
        Assert.Contains(payload.RecordedAt, timestamps);
    }
}
