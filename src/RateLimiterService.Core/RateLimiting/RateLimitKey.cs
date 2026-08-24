namespace RateLimiterService.Core.RateLimiting;

public sealed record RateLimitKey
{
    public RateLimitKey(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        Value = value;
    }

    public string Value { get; }
}
