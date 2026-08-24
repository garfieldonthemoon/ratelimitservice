using Microsoft.Extensions.DependencyInjection;
using RateLimiterService.Core.RateLimiting;
using RateLimiterService.Infrastructure.Storage;

namespace RateLimiterService.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddRateLimiterStorage(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.AddSingleton<IRateLimitStore, InMemoryRateLimitStore>();
        return services;
    }
}
