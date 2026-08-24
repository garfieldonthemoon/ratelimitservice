namespace RateLimiterService.Core.RateLimiting;

public sealed record RateLimitDecision(bool IsAllowed, RateLimitKey Key);
