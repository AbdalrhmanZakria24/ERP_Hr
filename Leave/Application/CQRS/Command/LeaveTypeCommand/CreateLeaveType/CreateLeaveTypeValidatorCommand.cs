namespace Leave.Application.CQRS.Command.LeaveTypeCommand.CreateLeaveType
{
    public class CreateLeaveTypeValidatorCommand:AbstractValidator<CreateLeaveTypeCommand>
    {
        public CreateLeaveTypeValidatorCommand()
        {
            RuleFor(c => c.name)
                .NotEmpty()
                .MaximumLength(250);

            RuleFor(x => x.defaultDays)
                .GreaterThan(0);


        }
    }
}
