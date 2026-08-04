namespace Leave.Application.CQRS.Command.LeaveRequestCommand.UpdateLeaveRequest
{
    public class UpdateLeaveRequestCommandValidator:AbstractValidator<UpdateLeaveRequestCommand>
    {
        public UpdateLeaveRequestCommandValidator()
        {
            RuleFor(c => c.leaveRequestId)
                .NotEmpty();
        }
    }
}
