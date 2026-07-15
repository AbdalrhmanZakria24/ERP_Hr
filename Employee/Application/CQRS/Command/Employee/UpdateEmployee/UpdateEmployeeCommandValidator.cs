namespace Employee.Application.CQRS.Command.Employee.UpdateEmployee
{
    public class UpdateEmployeeCommandValidator :AbstractValidator<UpdateEmployeeCommand>
    {
        public UpdateEmployeeCommandValidator()
        {
            RuleFor(c => c.FirstName)
               .MaximumLength(100);

            RuleFor(c => c.EmployeeId)
               .NotEmpty();

            RuleFor(c => c.MiddleName)
                .MaximumLength(100);

            RuleFor(c => c.LastName)
                .MaximumLength(100);

            RuleFor(c => c.Email)
                .MaximumLength(100)
                .EmailAddress();

            RuleFor(c => c.PhoneNumber)
                .Length(11);

            RuleFor(c => c.NationalId)
                .Length(14);

            RuleFor(c => c.Gender)
               .IsInEnum();

            RuleFor(c => c.EmploymentType)
               .IsInEnum();
        }
    }
}
