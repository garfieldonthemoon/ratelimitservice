namespace RateLimiterService.Core.RateLimiting;

public sealed record RateLimitAttempt(RateLimitKey Key, DateTimeOffset OccurredAt)
{
    public RateLimitAttempt(RateLimitKey key)
        : this(key, DateTimeOffset.UtcNow)
    {
    }
}
