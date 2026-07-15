namespace TenantServisce.Application.CQRS.Queries.GetTenantById
{
    public class GetOneQueryValidator :AbstractValidator<GetOneQuery>
    {
        public GetOneQueryValidator()
        {
            RuleFor(x => x.publicId)
                .NotEmpty();
        }
    }
}
