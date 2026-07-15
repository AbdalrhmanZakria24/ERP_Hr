namespace Identity.Applications.Interfaces
{
    public interface ISendEmail
    {
        public Task SendEmailAsync(string email, string subject, string htmlMessage);
    }
}
