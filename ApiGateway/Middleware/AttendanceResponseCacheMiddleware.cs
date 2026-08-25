using ApiGateway.Services.Interface;

namespace ApiGateway.Middleware
{
    public class AttendanceResponseCacheMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<AttendanceResponseCacheMiddleware> _logger;

        public AttendanceResponseCacheMiddleware(RequestDelegate next,
            ILogger<AttendanceResponseCacheMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context,ICacheService cacheService)
        {
            if(context.Request.Method != HttpMethods.Get)
            {
                await _next(context);
                return;
            }

            if (!context.Request.Path.StartsWithSegments("/api/Attendance/Attendance"))
            {
                await _next(context);
                return;
            }
            var tenantId = context.User.FindFirst("TenantId")?.Value;

            if(string.IsNullOrEmpty(tenantId))
            {
                await _next(context);
                return;
            }

            var cacheKey =
              $"tenant:{tenantId}:attendance:{context.Request.Path}{context.Request.QueryString}";

            var cachedResponse = await cacheService.GetAsync(cacheKey);

            if(cachedResponse is not null)
            {
                _logger.LogInformation("Attendance Cache HIT: {CacheKey}", cacheKey);

                context.Response.StatusCode = StatusCodes.Status200OK;
                context.Response.ContentType = "application/json";

                await context.Response.WriteAsync(cachedResponse);

                return;
            }

            _logger.LogInformation(
               "Attendance Cache MISS: {CacheKey}",
               cacheKey);

            var originalBody = context.Response.Body;

            await using var memoryStream= new MemoryStream();

            context.Response.Body = memoryStream;

            try
            {
                await _next(context);

                if(context.Response.StatusCode== StatusCodes.Status200OK)
                {
                    memoryStream.Position = 0;

                    using var reader = new StreamReader(memoryStream);

                    var responseBody = await reader.ReadToEndAsync();

                    await cacheService
                        .SetAsync(cacheKey, responseBody, TimeSpan.FromMinutes(1));


                    _logger.LogInformation(
                        "Attendance response cached: {CacheKey}",
                        cacheKey);

                    memoryStream.Position = 0;

                    await memoryStream.CopyToAsync(originalBody);
                }
                else
                {
                    memoryStream.Position = 0;

                    await memoryStream.CopyToAsync(originalBody);
                }
            }
            finally 
            {
                context.Response.Body = originalBody;
            }
        }
    }
}
