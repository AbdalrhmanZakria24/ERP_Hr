namespace Leave.Application.CQRS.Query.LeaveTypeQuey.GetOneLeaveType
{
    public sealed record GetOneLeaveTypeQuery(Guid leaveTypeId) : IRequest<ResultT<GetLeaveType>>;
}
