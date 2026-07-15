namespace Employee.Application.CQRS.Command.Department.CreateDepartment
{
    public class CreateDepartmentCommandValidator :AbstractValidator<CreateDepartmentCommand>
    {
        public CreateDepartmentCommandValidator()
        {
            RuleFor(c => c.name)
                .NotEmpty()
                .MaximumLength(500);

            RuleFor(c => c.description)
                .MaximumLength(1000);
        }
    }
}
