using ApiGateway.Middleware.Interface;

namespace ApiGateway.Middleware
{
    public class CorrelationIdAccessor : ICorrelationIdAccessor
    {

        private readonly IHttpContextAccessor _httpContextAccessor;

        public CorrelationIdAccessor(
            IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }
        public string? CorrelationId => throw new NotImplementedException();
    }
}
