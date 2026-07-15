using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;

namespace Identity.Applications.CQRS.Commands.ForgetPassword
{
    public class ForgetPasswordCommandHandler : IRequestHandler<ForgetPasswordCommand, Result>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ISendEmail _sendEmail;
        private readonly ILogger<ForgetPasswordCommandHandler> _logger;

        public ForgetPasswordCommandHandler(UserManager<ApplicationUser> userManager,
            IUnitOfWork unitOfWork,
            ISendEmail sendEmail,
            ILogger<ForgetPasswordCommandHandler> logger)
        {
            _userManager = userManager;
            _unitOfWork = unitOfWork;
            _sendEmail = sendEmail;
            _logger = logger;
        }

        private Result EditError(string code, string des, ErrorType errorType)
        {
            var error = new Error(code, des, errorType);

            return Result.Failure(error);
        }
        public async Task<Result> Handle(ForgetPasswordCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByEmailAsync(request.EmailOrUserName) ??
                await _userManager.FindByNameAsync(request.EmailOrUserName);

            if (user == null)
                return Result.Failure(Error.NotFound);

            if (!user.EmailConfirmed)
            {
                return EditError(
                    "ForgetPassword.Email",
                    "Please confirm your email first.",
                    ErrorType.Failure);
            }

            var otpNumbers = await _unitOfWork.ApplicationUserOtpreposatory
                .GetAsync(x => x.UserId == user.Id && !x.IsUsed);

            var count = otpNumbers.Count(x => x.CreatedOnUtc >= DateTime.UtcNow.AddHours(-24));

            if (count >= 3)
            {
                foreach (var i in otpNumbers)
                    i.Disable();
                await _unitOfWork.CommaitAsync();

                return EditError("ForgetPassword.Count ", "You tried too many attempts. Try again after 1 day", ErrorType.Failure);
            }

            var newotpNumber = RandomNumberGenerator.GetInt32(100000,999999).ToString();
            var expirTime = DateTime.UtcNow.AddMinutes(15);

            var userOtp = new ApplicationUserOtp(user.Id,newotpNumber,user.TenantId, expirTime);

            await _unitOfWork.ApplicationUserOtpreposatory.CreateAsync(userOtp,cancellationToken);

            await _unitOfWork.CommaitAsync();

            try
            {
                var html = EmailTemplateBuilder.SendOtp(user.FirstName, newotpNumber);

                await _sendEmail.SendEmailAsync(user.Email!, "Forget password otp", html);

            }catch (Exception ex)
            {
                _logger.LogError(ex, "Can not send otp");

                return EditError("ForgetPassword.Send otp", "Can not sent otp", ErrorType.Failure);
            }

            return Result.Success();

        }
    }
}
