namespace Employee.Application.CQRS.Command.Employee.CreateEmplyee
{
    public class CreateEmployeeCommandValidator :AbstractValidator<CreateEmployeeCommand>
    {
        public CreateEmployeeCommandValidator()
        {
            RuleFor(c=>c.FirstName)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(c=>c.MiddleName)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(c=>c.LastName)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(c=>c.Email)
                .NotEmpty()
                .MaximumLength(100)
                .EmailAddress();

            RuleFor(c=>c.PhoneNumber)
                .NotEmpty()
                .Length(11);

            RuleFor(c=>c.NationalId)
                .NotEmpty()
                .Length(14);

            RuleFor(c => c.BirthDate)
               .NotEmpty();

            RuleFor(c => c.Gender)
               .IsInEnum();

            RuleFor(c => c.DepartmentId)
               .NotEmpty();

            RuleFor(c => c.PositionId)
               .NotEmpty();

            RuleFor(c => c.BranchId)
               .NotEmpty();

            RuleFor(c => c.EmploymentType)
               .IsInEnum();
        }
    }
}
