namespace Identity.Applications.CQRS.Commands.Register
{
    public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
    {
        public RegisterCommandValidator()
        {
            RuleFor(x => x.firstName)
                .NotEmpty()
                .MaximumLength(500);

            RuleFor(x => x.middleName)
                .NotEmpty()
                .MaximumLength(500);

            RuleFor(x => x.lastName)
                .NotEmpty()
                .MaximumLength(500);

            RuleFor(x => x.email)
                .NotEmpty()
                .EmailAddress();

            RuleFor(x => x.userName)
                .NotEmpty()
                .MaximumLength(500);

            RuleFor(x => x.password)
                .NotEmpty();

            RuleFor(x => x.confirmPassword)
                .NotEmpty()
                .Equal(x=>x.password)
                .WithMessage("Password and Confirm Password must match.");

            RuleFor(c => c.code)
                .NotEmpty();

        }
    }
}
