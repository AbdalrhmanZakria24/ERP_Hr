using Microsoft.AspNetCore.Identity;
using static System.Net.WebRequestMethods;

namespace Identity.Applications.CQRS.Commands.ResetPassword
{
    public class ResetPasswordCommandHandler : IRequestHandler<ResetPasswordCommand, Result>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUnitOfWork _unitOfWork;

        public ResetPasswordCommandHandler(UserManager<ApplicationUser> userManager,IUnitOfWork unitOfWork)
        {
            _userManager = userManager;
            _unitOfWork = unitOfWork;
        }

        private Result EditError(string code, string des, ErrorType errorType)
        {
            var error = new Error(code, des, errorType);

            return Result.Failure(error);
        }

        public async Task<Result> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(request.userId);

            if (user is null)
                return EditError("ResetPassword.notfound", "User not found", ErrorType.Failure);

            var result = await _userManager.ResetPasswordAsync(user, request.token, request.password);

            if (!result.Succeeded)
            {
                var errors = string.Join(",",result.Errors.Select(c=>c.Description));

                return EditError("ResetPassword.result", errors, ErrorType.Failure);
            }

            var allOtp = await _unitOfWork.ApplicationUserOtpreposatory
                .GetAsync(x=>x.UserId == user.Id && !x.IsUsed);

            foreach(var otp in allOtp)
                otp.Disable();

            var refreshTokens =await _unitOfWork.RefreshTokenreposatory
                .GetAsync(x =>x.ApplicationUserId == user.Id &&!x.IsRevoked);

            foreach (var token in refreshTokens)
                token.Disable();

            await _unitOfWork.CommaitAsync();

            return Result.Success();

        }
    }
}
