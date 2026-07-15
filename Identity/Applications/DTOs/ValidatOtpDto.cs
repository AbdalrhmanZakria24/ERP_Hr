namespace Identity.Applications.DTOs
{
    public class ValidatOtpDto
    {
        public string UserId { get; init; } = default!;
        public string Token { get; set; } = string.Empty;
    }
}
