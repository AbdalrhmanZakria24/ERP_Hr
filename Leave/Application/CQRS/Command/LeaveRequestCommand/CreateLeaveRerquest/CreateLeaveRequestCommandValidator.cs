namespace Leave.Application.CQRS.Command.LeaveRequestCommand.CreateLeaveRerquest
{
    public class CreateLeaveRequestCommandValidator:AbstractValidator<CreateLeaveRequestCommand>
    {
        public CreateLeaveRequestCommandValidator()
        {
            RuleFor(c => c.employeeId)
                .NotEmpty();

            RuleFor(c => c.leaveTypeId)
                .NotEmpty();

            RuleFor(c => c.endDate)
                .GreaterThanOrEqualTo(c => c.startDate)
                .WithMessage("End date must be grater than start date");

        }
    }
}
