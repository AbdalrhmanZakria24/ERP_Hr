namespace Leave.Application.CQRS.Command.LeaveRequestCommand.CreateLeaveRerquest
{
    public sealed record CreateLeaveRequestCommand(Guid employeeId,
        Guid leaveTypeId,
        DateOnly startDate,
        DateOnly endDate,
        string? reason) : IRequest<ResultT<Guid>>;
}
