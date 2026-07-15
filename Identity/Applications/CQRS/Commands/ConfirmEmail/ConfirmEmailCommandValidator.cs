namespace Identity.Applications.CQRS.Commands.ConfirmEmail
{
    public class ConfirmEmailCommandValidator :AbstractValidator<ConfirmEmailCommand>
    {
        public ConfirmEmailCommandValidator()
        {
            RuleFor(x => x.userId)
                .NotEmpty();

            RuleFor(x => x.token)
                .NotEmpty();
        }
    }
}
