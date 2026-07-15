namespace Identity.Applications.CQRS.Queries.GetCurrentUser
{
    public class GetCurrentUserQuerieValidator :AbstractValidator<GetCurrentUserQuerie>
    {
        public GetCurrentUserQuerieValidator()
        {
            RuleFor(x => x.userId)
                .NotEmpty();
        }
    }
}
