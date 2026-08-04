namespace Leave.Application.CQRS.Command.LeaveTypeCommand.ActiveLeaveType
{
    public class ActiveLeaveTypeCommandValidator:AbstractValidator<ActiveLeaveTypeCommand>
    {
        public ActiveLeaveTypeCommandValidator()
        {
            RuleFor(c => c.leaveTypeId)
                .NotEmpty();
        }
    }
}
