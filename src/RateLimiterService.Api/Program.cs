using RateLimiterService.Api.Endpoints;
using RateLimiterService.Core.DependencyInjection;
using RateLimiterService.Infrastructure.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

var redisConnectionString = builder.Configuration.GetConnectionString("Redis")
    ?? throw new InvalidOperationException("Connection string 'Redis' is required.");

builder.Services.AddRateLimiterCore();
builder.Services.AddRateLimiterStorage(redisConnectionString);

var app = builder.Build();

app.MapRateLimiterEndpoints();

app.Run();

public partial class Program;
