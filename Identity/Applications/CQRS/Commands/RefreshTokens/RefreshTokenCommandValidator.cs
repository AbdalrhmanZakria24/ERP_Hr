namespace Identity.Applications.CQRS.Commands.RefreshTokens
{
    public class RefreshTokenCommandValidator :AbstractValidator<RefreshTokenCommand>
    {
        public RefreshTokenCommandValidator()
        {
            RuleFor(x => x.AccessToken)
                .NotEmpty();

            RuleFor(x => x.RefreshToken)
                .NotEmpty();
        }
    }
}
