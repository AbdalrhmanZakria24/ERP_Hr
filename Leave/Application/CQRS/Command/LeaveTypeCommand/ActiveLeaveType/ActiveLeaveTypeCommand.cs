namespace Leave.Application.CQRS.Command.LeaveTypeCommand.ActiveLeaveType
{
    public sealed record ActiveLeaveTypeCommand(Guid leaveTypeId) : IRequest<ResultT<Guid>>;
}
