namespace Employee.Application.CQRS.Command.Department.UpdateDepartment
{
    public class UpdateDepartmentCommandValidator :AbstractValidator<UpdateDepartmentCommand>
    {
        public UpdateDepartmentCommandValidator()
        {
            RuleFor(c => c.name)
                .MaximumLength(500);

            RuleFor(c => c.description)
                .MaximumLength(1000);
        }
    }
}
