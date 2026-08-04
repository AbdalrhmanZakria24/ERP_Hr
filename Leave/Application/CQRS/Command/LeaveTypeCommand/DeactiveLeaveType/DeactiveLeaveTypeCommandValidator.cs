namespace Leave.Application.CQRS.Command.LeaveTypeCommand.DeactiveLeaveType
{
    public class DeactiveLeaveTypeCommandValidator:AbstractValidator<DeactiveLeaveTypeCommand>
    {
        public DeactiveLeaveTypeCommandValidator()
        {

            RuleFor(c => c.leaveTypeId)
                .NotEmpty();
        }
    }
}
