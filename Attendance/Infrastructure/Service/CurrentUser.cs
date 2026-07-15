using System.Security.Claims;

namespace Attendance.Infrastructure.Service
{
    public class CurrentUser : ICurrentUser
    {
        private readonly IHttpContextAccessor _httpContext;

        public CurrentUser(IHttpContextAccessor httpContext)
        {
            _httpContext = httpContext;
        }
        public Guid TenantId
        {
            get
            {
                var value = _httpContext.HttpContext?
                    .User
                    .FindFirst("TenantId")?.Value;

                return Guid.Parse(value!);
            }
        }

        public string UserId
        {
            get
            {
                var value = _httpContext.HttpContext?
                    .User
                    .FindFirst(ClaimTypes.NameIdentifier)?
                    .Value;

                return value!;
            }
        }
    }
}
