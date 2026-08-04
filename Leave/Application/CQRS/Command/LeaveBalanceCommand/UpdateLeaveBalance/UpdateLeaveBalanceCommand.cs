namespace Leave.Application.CQRS.Command.LeaveBalanceCommand.UpdateLeaveBalance
{
    public sealed record UpdateLeaveBalanceCommand(Guid leaveBalanceId,
        int? year,
        int? usedDays) : IRequest<ResultT<Guid>>;
}
