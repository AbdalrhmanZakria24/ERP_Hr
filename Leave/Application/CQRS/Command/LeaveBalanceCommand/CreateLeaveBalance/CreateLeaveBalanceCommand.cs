namespace Leave.Application.CQRS.Command.LeaveBalanceCommand.CreateLeaveBalance
{
    public sealed record CreateLeaveBalanceCommand(Guid employeeId,
        Guid leaveTypeId,
        int usedDays,
        int year) : IRequest<ResultT<Guid>>;
}
