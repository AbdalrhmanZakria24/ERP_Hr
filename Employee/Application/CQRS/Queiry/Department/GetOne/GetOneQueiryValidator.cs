namespace Employee.Application.CQRS.Queiry.Department.GetOne
{
    public class GetOneQueiryValidator :AbstractValidator<GetOneQueiry>
    {
        public GetOneQueiryValidator()
        {
            RuleFor(x => x.DepartmentId)
                .NotEmpty();
        }
    }
}
