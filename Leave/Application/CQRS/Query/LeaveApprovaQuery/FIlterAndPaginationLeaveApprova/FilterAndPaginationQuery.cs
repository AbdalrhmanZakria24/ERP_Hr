namespace Leave.Application.CQRS.Query.LeaveApprovaQuery.FIlterAndPaginationLeaveApprova
{
    public sealed record FilterAndPaginationQuery(
        string? actionBy,
        LeaveRequestStatus? Status,
        DateTime? MinactionDate,
        DateTime? MaxactionDate,

        int PageSize =10,
        int  Page =1
        ) : IRequest<ResultT<PageResult<GetLeaveApprova>>>;
}
