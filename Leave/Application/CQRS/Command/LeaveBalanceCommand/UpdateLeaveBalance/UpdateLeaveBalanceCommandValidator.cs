namespace Leave.Application.CQRS.Command.LeaveBalanceCommand.UpdateLeaveBalance
{
    public class UpdateLeaveBalanceCommandValidator :AbstractValidator<UpdateLeaveBalanceCommand>
    {
        public UpdateLeaveBalanceCommandValidator()
        {
            RuleFor(x => x.leaveBalanceId)
                .NotEmpty();
        }
    }
}
