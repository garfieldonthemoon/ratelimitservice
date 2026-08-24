using RateLimiterService.Api.Endpoints;
using RateLimiterService.Core.DependencyInjection;
using RateLimiterService.Infrastructure.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRateLimiterCore();
builder.Services.AddRateLimiterStorage();

var app = builder.Build();

app.MapRateLimiterEndpoints();

app.Run();

public partial class Program;
