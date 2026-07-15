namespace Identity.Applications.Interfaces
{
    public interface IJwtTokenService
    {
        public  Task<string> GenerateJwtTokenAsync(ApplicationUser user);
    }
}
