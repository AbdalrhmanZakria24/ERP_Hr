using Identity.Applications.Interfaces;
using System.Net;
using System.Net.Mail;

namespace Identity.Infrastructure.Email_Sender
{
    public class SendEmail : ISendEmail
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<SendEmail> _logger;

        public SendEmail(IConfiguration configuration,ILogger<SendEmail> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task SendEmailAsync(string email,string subject ,string htmlMessage)
        {
            try
            {
                using var smtp = new SmtpClient
                {
                    Host = _configuration["EmailSettings:Host"]!,
                    Port = int.Parse(_configuration["EmailSettings:Port"]!),
                    EnableSsl = true,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(_configuration["EmailSettings:Email"],
                    _configuration["EmailSettings:Password"])
                };

                using var message = new MailMessage
                {
                    From=new MailAddress(_configuration["EmailSettings:Email"]!),
                    Body = htmlMessage,
                    Subject = subject,
                    IsBodyHtml = true
                };

                message.To.Add(email);

                await smtp.SendMailAsync(message);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error message {ex.Message}");
            }
        }
    }
}
