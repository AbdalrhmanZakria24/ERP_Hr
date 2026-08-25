using ApiGateway.Services.Interface;

namespace ApiGateway.Middleware
{
    public class AttendanceInvalidationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<AttendanceInvalidationMiddleware> _logger;

        public AttendanceInvalidationMiddleware(RequestDelegate next,
            ILogger<AttendanceInvalidationMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context, ICacheService cache)
        {
            if(context.Request.Method == HttpMethods.Get)
            {
                await _next(context);
                return;
            }

            if (!context.Request.Path
                .StartsWithSegments("/api/Attendance/Attendance"))
            {
                await _next(context);
                return;
            }

            await _next(context);

            if (context.Response.StatusCode >= 200 &&
                 context.Response.StatusCode < 300)
            {
                var tenantId = context.User.FindFirst("TenantId")?.Value;

                if (tenantId == null)
                    return;

                string prefix = $"tenant:{tenantId}:attendance:";

                await cache.RemoveByPrefixAsync(prefix);

                _logger.LogInformation(
                   "Attendance cache invalidated. Prefix: {Prefix}",
                   prefix);
            }
        }
    }
}
