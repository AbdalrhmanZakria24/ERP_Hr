using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Attendance.API.Exeptions
{
    public class GlobelExceptionHandleing : IExceptionHandler
    {
        private readonly ILogger<GlobelExceptionHandleing> _logger;

        public GlobelExceptionHandleing(ILogger<GlobelExceptionHandleing> logger)
        {
            _logger = logger;
        }
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            if(exception is ValidationException validationException)
            {
                httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;

                _logger.LogWarning(exception, exception.Message);

                var errors = validationException.Errors
                    .GroupBy(c=>c.PropertyName)
                    .ToDictionary(c=>c.Key ,g=>g.Select(c=>c.ErrorMessage)
                    .ToArray());

                var problem = new ValidationProblemDetails(errors)
                {
                    Status = StatusCodes.Status400BadRequest,
                    Detail = exception.Message,
                    Title = exception.GetType().Name,
                };

                await httpContext.Response.WriteAsJsonAsync(problem);

                return true;
            }

            httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

            _logger.LogError(exception, exception.Message);

            var serverProblem = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Detail = exception.Message,
                Title = exception.GetType().Name,
            };

            await httpContext.Response.WriteAsJsonAsync(serverProblem);

            return true;
        }
    }
}
