namespace Employee.Application.CQRS.Queiry.Branch.GetOne
{
    public class GetBranchQueryValidator :AbstractValidator<GetBranchQuery>
    {
        public GetBranchQueryValidator()
        {
            RuleFor(c => c.BranchId)
                .NotEmpty();
        }
    }
}
