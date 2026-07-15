namespace Identity.Applications.DTOs
{
    public class ResetPassword
    {
        public string Password { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
