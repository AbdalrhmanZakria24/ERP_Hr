namespace Leave.Application.CQRS.Query.LeaveBalcnceQuery.GetOneLeaveBalance
{
    public sealed record GetOneLeaveBalanceQuey(Guid leaveBalanceId) 
        : IRequest<ResultT<GetLeaveBalance>>;
}
