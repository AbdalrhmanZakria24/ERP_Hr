namespace Leave.Application.CQRS.Command.LeaveTypeCommand.UpdateLeaveType
{
    public sealed record UpdateLeaveTypeCommand(Guid leaveTypeId,
        string? name,
        int? defaultDays,
        bool? isPaid,
        bool? requiresApproval) : IRequest<ResultT<Guid>>;
}
