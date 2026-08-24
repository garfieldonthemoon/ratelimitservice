namespace RateLimiterService.Api.Endpoints;

public static class RateLimiterEndpoints
{
    public static IEndpointRouteBuilder MapRateLimiterEndpoints(this IEndpointRouteBuilder app)
    {
        ArgumentNullException.ThrowIfNull(app);

        // The single public endpoint will be mapped here in a later step.
        return app;
    }
}
