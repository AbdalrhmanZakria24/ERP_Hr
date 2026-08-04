namespace Leave.Application.CQRS.Command.LeaveTypeCommand.CreateLeaveType
{
    public sealed record CreateLeaveTypeCommand(string name,
        int defaultDays,
        bool isPaid,
        bool requiresApproval) : IRequest<ResultT<Guid>>;
}
