using System.Security.Claims;

namespace Leave.Infrastructure.Servies
{
    public class CurrentUser : ICurrentUser
    {
        private readonly IHttpContextAccessor _httpContext;

        public CurrentUser(IHttpContextAccessor httpContext)
        {
            _httpContext = httpContext;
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

        public Guid TenantId
        {
            get
            {
                var value = _httpContext.HttpContext?
                    .User.FindFirst("TenantId")?
                    .Value;

                return Guid.Parse(value!);
            }
        }
    }
}
