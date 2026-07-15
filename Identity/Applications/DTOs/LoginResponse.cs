namespace Identity.Applications.DTOs
{
    public class LoginResponse
    {
        public string AdminId { get; set; } = string.Empty;
        public Guid TenantId { get; set; }
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public DateTime RefreshTokenExpire { get; set; } 
    }
}
