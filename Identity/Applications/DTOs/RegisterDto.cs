namespace Identity.Applications.DTOs
{
    public class RegisterDto
    {
        public string firstName { get; set; } = string.Empty;
        public string middleName { get; set; } = string.Empty;
        public string lastName { get; set; } = string.Empty;
        public string email { get; set; } = string.Empty;
        public string userName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string confirmPassword { get; set; } = string.Empty;
    }
}
