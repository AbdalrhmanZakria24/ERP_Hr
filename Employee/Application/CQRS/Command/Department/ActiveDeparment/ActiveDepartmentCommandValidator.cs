namespace Employee.Application.CQRS.Command.Department.ActiveDeparment
{
    public class ActiveDepartmentCommandValidator : AbstractValidator<ActiveDepartmentCommand>
    {
        public ActiveDepartmentCommandValidator()
        {
            RuleFor(c => c.departmentId)
                .NotEmpty();
        }
    }
}
