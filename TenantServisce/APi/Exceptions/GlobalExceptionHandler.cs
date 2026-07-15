using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace TenantServisce.APi.Exceptions
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            if(exception is ValidationException validationException)
            {
                httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;

                _logger.LogError(exception, exception.Message);

                var problemD = new ProblemDetails
                {
                    Status = StatusCodes.Status500InternalServerError,
                    Title = exception.GetType().Name,
                    Detail = exception.Message
                };

                await httpContext.Response.WriteAsJsonAsync(problemD);


                return true;
            }

            httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

            _logger.LogError(exception, exception.Message);

            var problem = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Server Error",
                Detail = "An unexpected error occurred."
            };

            await httpContext.Response.WriteAsJsonAsync(problem);

            return true;
        }
    }
}
