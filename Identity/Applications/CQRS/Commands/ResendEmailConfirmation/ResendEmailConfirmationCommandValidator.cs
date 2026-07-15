namespace Identity.Applications.CQRS.Commands.ResendEmailConfirmation
{
    public class ResendEmailConfirmationCommandValidator :AbstractValidator<ResendEmailConfirmationCommand>
    {
        public ResendEmailConfirmationCommandValidator()
        {
            RuleFor(c => c.EmailOrUsername)
                .NotEmpty();
        }
    }
}
