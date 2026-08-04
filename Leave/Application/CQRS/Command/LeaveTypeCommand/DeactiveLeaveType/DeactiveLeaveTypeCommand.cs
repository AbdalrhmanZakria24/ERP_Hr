namespace Leave.Application.CQRS.Command.LeaveTypeCommand.DeactiveLeaveType
{
    public sealed record DeactiveLeaveTypeCommand(Guid leaveTypeId) : IRequest<ResultT<Guid>>
;
}
