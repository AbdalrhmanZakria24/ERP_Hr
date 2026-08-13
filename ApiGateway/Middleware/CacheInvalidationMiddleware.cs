using ApiGateway.Services.Interface;

namespace ApiGateway.Middleware
{
    public class CacheInvalidationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<CacheInvalidationMiddleware> _logger;

        public CacheInvalidationMiddleware(RequestDelegate next,ILogger<CacheInvalidationMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context,ICacheService cache)
        {
            if(context.Request.Method == HttpMethods.Get)
            {
                await _next(context);
                return;
            }

            if (!context.Request.Path.StartsWithSegments(
               "/api/Employee/Employee"))
            {
                await _next(context);
                return;
            }

            await _next(context);

            if(context.Response.StatusCode >=200 &&
                context.Response.StatusCode < 300)
            {
                var tenantId = context.User.FindFirst("TenantId")?.Value;

                if (tenantId == null)
                    return;

                var prefix =
                   $"tenant:{tenantId}:employees:";

                await cache.RemoveByPrefixAsync(prefix);

                _logger.LogInformation(
                   "Employee cache invalidated. Prefix: {Prefix}",
                   prefix);
            }
        }
    }
}
