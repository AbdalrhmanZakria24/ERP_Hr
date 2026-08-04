namespace Leave.Application.CQRS.Query.LeaveBalcnceQuery.FilterAndPaginationLeaveBalance
{
    public sealed record FilterAndPaginationLeaveBalanceQuery(
       Guid? LeaveTypeId,

       int? MaxUsedDays,
       int? MinUsedDays,

       int? MaxRemainingDays,
       int? MinRemainingDays,

       int? Year,
       
       int pageSize = 10,
       int page =1) : IRequest<ResultT<PageResult<GetLeaveBalance>>>;
}
