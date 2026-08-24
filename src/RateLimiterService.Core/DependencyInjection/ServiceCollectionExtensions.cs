using Microsoft.Extensions.DependencyInjection;
using RateLimiterService.Core.RateLimiting;

namespace RateLimiterService.Core.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddRateLimiterCore(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.AddSingleton<IRateLimitService, RateLimitService>();
        return services;
    }
}
