using RateLimiterService.Core.RateLimiting;
using RateLimiterService.Infrastructure.Storage;

namespace RateLimiterService.UnitTests;

public sealed class InMemoryRateLimitStoreTests
{
    [Fact]
    public async Task RecordAttemptAsync_keeps_timestamps_isolated_per_key()
    {
        var store = new InMemoryRateLimitStore();
        var first = new RateLimitKey("a");
        var second = new RateLimitKey("b");
        var firstTime = new DateTimeOffset(2026, 8, 24, 12, 0, 0, TimeSpan.Zero);
        var secondTime = firstTime.AddSeconds(1);

        await store.RecordAttemptAsync(first, firstTime);
        await store.RecordAttemptAsync(second, secondTime);

        Assert.Equal([firstTime], await store.GetAttemptTimestampsAsync(first));
        Assert.Equal([secondTime], await store.GetAttemptTimestampsAsync(second));
    }
}
