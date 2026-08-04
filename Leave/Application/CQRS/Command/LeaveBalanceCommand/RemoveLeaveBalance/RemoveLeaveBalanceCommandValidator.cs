namespace Leave.Application.CQRS.Command.LeaveBalanceCommand.RemoveLeaveBalance
{
    public class RemoveLeaveBalanceCommandValidator :AbstractValidator<RemoveLeaveBalanceCommand>
    {
        public RemoveLeaveBalanceCommandValidator()
        {
            RuleFor(c => c.leaveBalanceId)
                .NotEmpty();
        }
    }
}
