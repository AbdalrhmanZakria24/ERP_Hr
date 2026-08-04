namespace Leave.Application.CQRS.Command.LeaveBalanceCommand.RemoveLeaveBalance
{
    public sealed record RemoveLeaveBalanceCommand(Guid leaveBalanceId) : IRequest<ResultT<Guid>>;
}
