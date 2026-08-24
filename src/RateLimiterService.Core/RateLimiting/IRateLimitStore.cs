namespace RateLimiterService.Core.RateLimiting;

public interface IRateLimitStore
{
    Task<IReadOnlyList<DateTimeOffset>> GetAttemptTimestampsAsync(
        RateLimitKey key,
        CancellationToken cancellationToken = default);

    Task RecordAttemptAsync(
        RateLimitKey key,
        DateTimeOffset occurredAt,
        CancellationToken cancellationToken = default);
}
