namespace RateLimiterService.Core.RateLimiting;

public sealed class RateLimitService : IRateLimitService
{
    private readonly IRateLimitStore _store;

    public RateLimitService(IRateLimitStore store)
    {
        ArgumentNullException.ThrowIfNull(store);
        _store = store;
    }

    public async Task<RateLimitDecision> EvaluateAsync(
        RateLimitAttempt attempt,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(attempt);

        await _store.RecordAttemptAsync(attempt.Key, attempt.OccurredAt, cancellationToken);

        // Policy evaluation will be added with the public endpoint.
        return new RateLimitDecision(IsAllowed: true, attempt.Key);
    }
}
