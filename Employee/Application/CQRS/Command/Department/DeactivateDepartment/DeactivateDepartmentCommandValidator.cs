namespace Employee.Application.CQRS.Command.Department.DeactivateDepartment
{
    public class DeactivateDepartmentCommandValidator :AbstractValidator<DeactivateDepartmentCommand>
    {
        public DeactivateDepartmentCommandValidator()
        {

            RuleFor(c => c.DepartmentId)
                .NotEmpty();
        }
    }
}
