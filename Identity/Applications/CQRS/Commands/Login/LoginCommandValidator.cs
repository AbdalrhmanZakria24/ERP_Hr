namespace Identity.Applications.CQRS.Commands.Login
{
    public class LoginCommandValidator : AbstractValidator<LoginCommand>
    {
        public LoginCommandValidator()
        {
            RuleFor(c => c.EmailOrUserName)
                .NotEmpty();

            RuleFor(c => c.password)
                .NotEmpty();
        }
    }
}
