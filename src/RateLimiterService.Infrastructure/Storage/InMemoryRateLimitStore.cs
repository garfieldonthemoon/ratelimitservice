using System.Collections.Concurrent;
using RateLimiterService.Core.RateLimiting;

namespace RateLimiterService.Infrastructure.Storage;

public sealed class InMemoryRateLimitStore : IRateLimitStore
{
    private readonly ConcurrentDictionary<string, List<DateTimeOffset>> _attempts = new();

    public Task<IReadOnlyList<DateTimeOffset>> GetAttemptTimestampsAsync(
        RateLimitKey key,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(key);
        cancellationToken.ThrowIfCancellationRequested();

        if (!_attempts.TryGetValue(key.Value, out var timestamps))
        {
            return Task.FromResult<IReadOnlyList<DateTimeOffset>>([]);
        }

        lock (timestamps)
        {
            return Task.FromResult<IReadOnlyList<DateTimeOffset>>(timestamps.ToArray());
        }
    }

    public Task RecordAttemptAsync(
        RateLimitKey key,
        DateTimeOffset occurredAt,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(key);
        cancellationToken.ThrowIfCancellationRequested();

        var timestamps = _attempts.GetOrAdd(key.Value, static _ => []);
        lock (timestamps)
        {
            timestamps.Add(occurredAt);
        }

        return Task.CompletedTask;
    }
}
