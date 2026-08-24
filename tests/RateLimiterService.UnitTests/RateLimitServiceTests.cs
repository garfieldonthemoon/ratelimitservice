using RateLimiterService.Core.RateLimiting;

namespace RateLimiterService.UnitTests;

public sealed class RateLimitServiceTests
{
    [Fact]
    public async Task EvaluateAsync_records_the_attempt_and_allows_it()
    {
        var store = new FakeRateLimitStore();
        var sut = new RateLimitService(store);
        var key = new RateLimitKey("client-1");
        var occurredAt = new DateTimeOffset(2026, 8, 24, 12, 0, 0, TimeSpan.Zero);

        var decision = await sut.EvaluateAsync(new RateLimitAttempt(key, occurredAt));

        Assert.True(decision.IsAllowed);
        Assert.Equal(key, decision.Key);
        Assert.Equal([occurredAt], store.Timestamps);
    }

    private sealed class FakeRateLimitStore : IRateLimitStore
    {
        public List<DateTimeOffset> Timestamps { get; } = [];

        public Task<IReadOnlyList<DateTimeOffset>> GetAttemptTimestampsAsync(
            RateLimitKey key,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IReadOnlyList<DateTimeOffset>>(Timestamps);
        }

        public Task RecordAttemptAsync(
            RateLimitKey key,
            DateTimeOffset occurredAt,
            CancellationToken cancellationToken = default)
        {
            Timestamps.Add(occurredAt);
            return Task.CompletedTask;
        }
    }
}
