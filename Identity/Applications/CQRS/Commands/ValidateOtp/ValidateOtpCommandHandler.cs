using Microsoft.AspNetCore.Identity;

namespace Identity.Applications.CQRS.Commands.ValidateOtp
{
    public class ValidateOtpCommandHandler : IRequestHandler<ValidateOtpCommand, ResultT<ValidatOtpDto>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUnitOfWork _unitOfWork;

        public ValidateOtpCommandHandler(UserManager<ApplicationUser> userManager,
            IUnitOfWork unitOfWork)
        {
            _userManager = userManager;
            _unitOfWork = unitOfWork;
        }

        private ResultT<ValidatOtpDto> EditError(string code, string des, ErrorType errorType)
        {
            var error = new Error(code, des, errorType);

            return ResultT<ValidatOtpDto>.Failure(error);
        }
        public async Task<ResultT<ValidatOtpDto>> Handle(ValidateOtpCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(request.userId);

            if (user is null)
                return ResultT<ValidatOtpDto>.Failure(Error.NotFound);

            var otp = await _unitOfWork.ApplicationUserOtpreposatory
                .GetOneAsync(x=>x.UserId == request.userId &&
                x.Code == request.otp &&
                x.ExpiresOnUtc > DateTime.UtcNow &&
                !x.IsUsed);

            if (otp is null)
                return EditError("ValidateOtp.notFound", "Invalid or expired OTP.", ErrorType.Failure);

            otp.Disable();

            await _unitOfWork.CommaitAsync();

            var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);

            var validateDto = new ValidatOtpDto
            {
                UserId = request.userId,
                Token = resetToken,
            };

            return ResultT<ValidatOtpDto>.Success(validateDto);

        }
    }
}
