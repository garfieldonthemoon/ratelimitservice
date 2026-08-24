namespace RateLimiterService.Core.RateLimiting;

public interface IRateLimitService
{
    Task<RateLimitDecision> EvaluateAsync(
        RateLimitAttempt attempt,
        CancellationToken cancellationToken = default);
}
