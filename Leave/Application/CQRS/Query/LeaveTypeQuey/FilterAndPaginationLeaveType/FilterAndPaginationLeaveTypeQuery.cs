namespace Leave.Application.CQRS.Query.LeaveTypeQuey.FilterAndPaginationLeaveType
{
    public sealed record FilterAndPaginationLeaveTypeQuery(
        string? name,
        int? MaxDefaultDays,
        int? MinDefaultDays,
        bool? IsPaid,
        bool? RequiresApproval,
        bool? IsActive,
        
        int PageSize = 10,
        int Page =1) : IRequest<ResultT<PageResult<GetLeaveType>>>;
}
