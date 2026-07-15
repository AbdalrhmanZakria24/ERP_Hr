namespace Identity.Applications.CQRS.Commands.ValidateOtp
{
    public class ValidateOtpCommandValidator :AbstractValidator<ValidateOtpCommand>
    {
        public ValidateOtpCommandValidator()
        {
            RuleFor(x => x.otp)
                .NotEmpty();

            RuleFor(x => x.userId)
                .NotEmpty();
        }
    }
}
