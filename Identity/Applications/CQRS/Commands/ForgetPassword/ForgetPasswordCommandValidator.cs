namespace Identity.Applications.CQRS.Commands.ForgetPassword
{
    public class ForgetPasswordCommandValidator :AbstractValidator<ForgetPasswordCommand>
    {
        public ForgetPasswordCommandValidator()
        {
            RuleFor(x => x.EmailOrUserName)
                .NotEmpty();
        }
    }
}
