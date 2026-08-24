using RateLimiterService.Core.RateLimiting;

namespace RateLimiterService.Api.Endpoints;

public static class RateLimiterEndpoints
{
    public static IEndpointRouteBuilder MapRateLimiterEndpoints(this IEndpointRouteBuilder app)
    {
        ArgumentNullException.ThrowIfNull(app);

        app.MapGet("/rate-limit", HandleGetAsync);
        return app;
    }

    private static async Task<IResult> HandleGetAsync(
        string? clientId,
        IRateLimitService rateLimiter,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(clientId))
        {
            return Results.BadRequest(new { error = "clientId is required." });
        }

        var occurredAt = DateTimeOffset.UtcNow;
        var decision = await rateLimiter.EvaluateAsync(
            new RateLimitAttempt(new RateLimitKey(clientId), occurredAt),
            cancellationToken);

        return Results.Ok(new RateLimitResponse(decision.Key.Value, decision.IsAllowed, occurredAt));
    }

    public sealed record RateLimitResponse(string ClientId, bool IsAllowed, DateTimeOffset RecordedAt);
}
