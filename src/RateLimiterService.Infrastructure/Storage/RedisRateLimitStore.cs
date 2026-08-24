using RateLimiterService.Core.RateLimiting;
using StackExchange.Redis;

namespace RateLimiterService.Infrastructure.Storage;

public sealed class RedisRateLimitStore : IRateLimitStore
{
    private const string KeyPrefix = "ratelimit:attempts:";
    private readonly IConnectionMultiplexer _redis;

    public RedisRateLimitStore(IConnectionMultiplexer redis)
    {
        ArgumentNullException.ThrowIfNull(redis);
        _redis = redis;
    }

    public async Task<IReadOnlyList<DateTimeOffset>> GetAttemptTimestampsAsync(
        RateLimitKey key,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(key);
        cancellationToken.ThrowIfCancellationRequested();

        var entries = await _redis.GetDatabase()
            .SortedSetRangeByScoreWithScoresAsync(RedisKey(key));

        return entries
            .Select(entry => DateTimeOffset.FromUnixTimeMilliseconds((long)entry.Score))
            .ToArray();
    }

    public async Task RecordAttemptAsync(
        RateLimitKey key,
        DateTimeOffset occurredAt,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(key);
        cancellationToken.ThrowIfCancellationRequested();

        var score = occurredAt.ToUnixTimeMilliseconds();
        var member = $"{score}:{Guid.NewGuid():N}";

        await _redis.GetDatabase().SortedSetAddAsync(RedisKey(key), member, score);
    }

    private static string RedisKey(RateLimitKey key) => $"{KeyPrefix}{key.Value}";
}
