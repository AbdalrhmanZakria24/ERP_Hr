namespace Employee.Application.CQRS.Queiry.Position.GetOne
{
    public class GetOneQueiryValidator :AbstractValidator<GetOneQueiry>
    {
        public GetOneQueiryValidator()
        {
            RuleFor(x => x.positionId)
                .NotEmpty();
        }
    }
}
