namespace Attendance.Application.CQRS.Query.ShiftAssignmentQuery.FilterAndPaginationShiftAssignment
{
    public sealed record FilterShiftAssignmentQuery(
        Guid? EmployeeId,
        Guid? ShiftId,
        DateOnly? FromDate,
        DateOnly? ToDate,

        int PageNumber = 1,
        int PageSize = 10) : IRequest<ResultT<PagedResult<GetOneShiftAssignment>>>;
}
