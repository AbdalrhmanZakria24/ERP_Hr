namespace Leave.Application.CQRS.Query.LeaveRequestQuery.GetOneLeaveRequest
{
    public record GetOneLeaveRequestQuery(Guid leaveRequestId) 
        : IRequest<ResultT<GetLeaveRequest>>;
}
