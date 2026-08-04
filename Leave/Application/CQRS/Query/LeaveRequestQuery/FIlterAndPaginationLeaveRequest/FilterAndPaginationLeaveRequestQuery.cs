namespace Leave.Application.CQRS.Query.LeaveRequestQuery.FIlterAndPaginationLeaveRequest
{
    public sealed record FilterAndPaginationLeaveRequestQuery(
        Guid? LeaveTypeId,
        DateOnly? StartDate,
        DateOnly? EndDate,
        int? MaxNumberOfDays,
        int? MinNumberOfDays,
        LeaveRequestStatus? Status,
        string? ApprovedBy,

        int pageSize=10,
        int page =1
        ) : IRequest<ResultT<PageResult<GetLeaveRequest>>>;
}
