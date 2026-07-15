using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace Identity.Applications.CQRS.Commands.ResendEmailConfirmation
{
    public class ResendEmailConfirmationCommandHandler : IRequestHandler<ResendEmailConfirmationCommand, Result>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ISendEmail _sendEmail;
        private readonly ILogger<ResendEmailConfirmationCommandHandler> _logger;
        private readonly ClientAppOptions _clientApp;

        public ResendEmailConfirmationCommandHandler(
            UserManager<ApplicationUser> userManager,
            IOptions<ClientAppOptions> clientAppoptions,
            ISendEmail sendEmail,
            ILogger<ResendEmailConfirmationCommandHandler> logger)
        {
            _userManager = userManager;
            _sendEmail = sendEmail;
            _logger = logger;
            _clientApp = clientAppoptions.Value;
        }
        private Result EditError(string code, string des, ErrorType errorType)
        {
            var error = new Kernel.SharedKernel.Results.Error(code, des, errorType);

            return Result.Failure(error);
        }
        public async Task<Result> Handle(ResendEmailConfirmationCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByEmailAsync(request.EmailOrUsername) ??
                await _userManager.FindByNameAsync(request.EmailOrUsername);

            if (user is null)
                return EditError("ResendEmailConfirmation.InvalidEmailOrUserName",
                    "Invalid Email Or UserName",
                    ErrorType.Failure);

            if (user.EmailConfirmed)
                return Result.Success();

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var encodedToken = Uri.EscapeDataString(token);

            var confirmationLink =
                 $"{_clientApp.BaseUrl}/api/Account/confirm-email/{user.Id}/{encodedToken}";

            try
            {
                var html = EmailTemplateBuilder.ConfirmEmail(user.FirstName, confirmationLink);

                await _sendEmail.SendEmailAsync(user.Email!, "Confirm your email", html);
            }catch (Exception ex)
            {
                _logger.LogError(ex, "Send email error");

                return EditError("ResendEmailConfirmation.SendEmail", "Send email error", ErrorType.Failure);
            }

            return Result.Success();
        }
    }
}
