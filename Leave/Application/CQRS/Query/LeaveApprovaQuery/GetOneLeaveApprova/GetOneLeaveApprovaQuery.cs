namespace Leave.Application.CQRS.Query.LeaveApprovaQuery.GetOneLeaveApprova
{
    public sealed record GetOneLeaveApprovaQuery(Guid leaveApprovaId)
        : IRequest<ResultT<GetLeaveApprova>>;
}
