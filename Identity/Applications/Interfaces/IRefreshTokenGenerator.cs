using System.Security.Claims;

namespace Identity.Applications.Interfaces
{
    public interface IRefreshTokenGenerator
    {
        public string GenerateRefreshToken();
        public ClaimsPrincipal GetPrincipalFromExpiredToken(string token);
    }
}
