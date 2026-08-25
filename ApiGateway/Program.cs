using ApiGateway.Middleware;
using ApiGateway.Middleware.Interface;
using ApiGateway.Services;
using ApiGateway.Services.Interface;
using Kernel.AspNetCore.Extensions;
using Microsoft.AspNetCore.RateLimiting;
using Scalar.AspNetCore;
using StackExchange.Redis;
using System.Threading.RateLimiting;

namespace ApiGateway
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Reverse Proxy
            builder.Services
                .AddReverseProxy()
                .LoadFromConfig(
                    builder.Configuration.GetSection("ReverseProxy"))
                .AddTransforms<CorrelationIdTransform>();

            // Redis
            var redisConnection =
                builder.Configuration.GetConnectionString("Redis")
                ?? "redis:6379";

            builder.Services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = redisConnection;
            });

            builder.Services.AddSingleton<IConnectionMultiplexer>(
                ConnectionMultiplexer.Connect(redisConnection));

            builder.Services.AddScoped<ICacheService, RedisCacheService>();
            builder.Services.AddScoped<IDistributedLockService, RedisDistributedLockService>();

            // JWT
            builder.Services.AddJwtAuthentication(
                builder.Configuration);

            // CORS
            builder.Services.AddCors(option =>
            {
                option.AddPolicy("FrontendPolicy", policy =>
                {
                    policy.WithOrigins("http://localhost:4200")
                    .AllowAnyHeader()
                    .AllowAnyMethod();
                });
            });

            // Rate Limiting
            builder.Services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode =
                    StatusCodes.Status429TooManyRequests;

                options.AddPolicy("user-rate-limit", context =>
                {
                    var userId = context.User.FindFirst("sub")?.Value;

                    var partitionKey = string.IsNullOrEmpty(userId)
                        ? "anonymous"
                        : userId;

                    return RateLimitPartition.GetTokenBucketLimiter(
                        partitionKey,
                        _ => new TokenBucketRateLimiterOptions
                        {
                            TokenLimit = 10,
                            TokensPerPeriod = 5,
                            ReplenishmentPeriod = TimeSpan.FromSeconds(1),
                            AutoReplenishment = true,
                            QueueLimit = 0
                        });
                });

                options.AddPolicy("login-rate-limit", context =>
                {
                    var ip = context.Connection.RemoteIpAddress?
                        .ToString() ?? "unknown";

                    return RateLimitPartition.GetTokenBucketLimiter(
                        ip,
                        _ => new TokenBucketRateLimiterOptions
                        {
                            TokenLimit = 5,
                            TokensPerPeriod = 1,
                            ReplenishmentPeriod = TimeSpan.FromMinutes(1),
                            AutoReplenishment = true,
                            QueueLimit = 0
                        });
                });
            });

            // HttpContextAccessor
            builder.Services.AddHttpContextAccessor();

            // DI
            builder.Services.AddScoped<ICorrelationIdAccessor, CorrelationIdAccessor>();

            var app = builder.Build();

            // HTTPS redirection is disabled for Docker internal HTTP communication.
            // app.UseHttpsRedirection();

            app.UseMiddleware<CorrelationIdMiddleware>();

            app.UseCors("FrontendPolicy");

            app.UseAuthentication();
            app.UseAuthorization();
            app.UseRateLimiter();

            app.UseMiddleware<ResponseCacheMiddleware>();
            app.UseMiddleware<AttendanceResponseCacheMiddleware>();
            app.UseMiddleware<AttendanceInvalidationMiddleware>();
            app.UseMiddleware<CacheInvalidationMiddleware>();

            app.MapGet("/", () => "Hello World!");

            app.MapReverseProxy();

            app.MapScalarApiReference();

            app.Run();
        }
    }
}