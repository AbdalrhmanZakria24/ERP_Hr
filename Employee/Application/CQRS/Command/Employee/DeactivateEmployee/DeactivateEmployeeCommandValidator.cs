namespace Employee.Application.CQRS.Command.Employee.DeactivateEmployee
{
    public class DeactivateEmployeeCommandValidator :AbstractValidator<DeactivateEmployeeCommand>
    {
        public DeactivateEmployeeCommandValidator()
        {

            RuleFor(c => c.EmployeeId)
                .NotEmpty();
        }
    }
}
