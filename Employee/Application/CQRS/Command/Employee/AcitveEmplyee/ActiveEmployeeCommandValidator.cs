namespace Employee.Application.CQRS.Command.Employee.ActiveEmployee
{
    public class ActiveEmployeeCommandValidator : AbstractValidator<ActiveEmployeeCommand>
    {
        public ActiveEmployeeCommandValidator()
        {
            RuleFor(c => c.EmployeeId)
                .NotEmpty();
        }
    }
}
