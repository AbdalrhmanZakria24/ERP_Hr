namespace Leave.Application.CQRS.Command.LeaveTypeCommand.UpdateLeaveType
{
    public class UpdateLeaveTypeCommandValidator :AbstractValidator<UpdateLeaveTypeCommand>
    {
        public UpdateLeaveTypeCommandValidator()
        {
            RuleFor(c => c.leaveTypeId)
                .NotEmpty();
        }
    }
}
