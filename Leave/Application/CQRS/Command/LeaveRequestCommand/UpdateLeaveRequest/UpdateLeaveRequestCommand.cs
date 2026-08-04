namespace Leave.Application.CQRS.Command.LeaveRequestCommand.UpdateLeaveRequest
{
    public sealed record UpdateLeaveRequestCommand(Guid leaveRequestId,
        Guid? leaveTypeId,
        DateOnly? startDate,
        DateOnly? endDate,
        string? reason) : IRequest<ResultT<Guid>>;
}
