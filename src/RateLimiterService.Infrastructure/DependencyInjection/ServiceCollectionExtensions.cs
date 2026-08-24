using Microsoft.Extensions.DependencyInjection;
using RateLimiterService.Core.RateLimiting;
using RateLimiterService.Infrastructure.Storage;
using StackExchange.Redis;

namespace RateLimiterService.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddRateLimiterStorage(
        this IServiceCollection services,
        string redisConnectionString)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentException.ThrowIfNullOrWhiteSpace(redisConnectionString);

        services.AddSingleton<IConnectionMultiplexer>(_ =>
            ConnectionMultiplexer.Connect(redisConnectionString));
        services.AddSingleton<IRateLimitStore, RedisRateLimitStore>();
        return services;
    }
}
