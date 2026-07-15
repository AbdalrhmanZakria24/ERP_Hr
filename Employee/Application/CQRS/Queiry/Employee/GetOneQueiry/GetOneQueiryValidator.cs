namespace Employee.Application.CQRS.Queiry.Employee.GetOneQueiry
{
    public class GetOneQueiryValidator :AbstractValidator<GetOneQueiry>
    {
        public GetOneQueiryValidator()
        {
            RuleFor(c => c.EmployeeId)
                .NotEmpty();
        }
    }
}
