namespace Identity.Applications.CQRS.Commands.ResetPassword
{
    public class ResetPasswordCommandValidator :AbstractValidator<ResetPasswordCommand>
    {
        public ResetPasswordCommandValidator()
        {
            RuleFor(c => c.password)
                .NotEmpty();

            RuleFor(c => c.confirmPassword)
                .Equal(c => c.password)
                .NotEmpty();

            RuleFor(x => x.token)
                .NotEmpty();

            RuleFor(c => c.userId)
                .NotEmpty();
        }
    }
}
