namespace Leave.Application.CQRS.Command.LeaveApprovaCommand.CreateLeaveApprova
{
    public sealed record CreateLeaveApprovaCommand(Guid leaveRequestId,
        LeaveRequestStatus status,
        string? notes) : IRequest<ResultT<Guid>>;
}
