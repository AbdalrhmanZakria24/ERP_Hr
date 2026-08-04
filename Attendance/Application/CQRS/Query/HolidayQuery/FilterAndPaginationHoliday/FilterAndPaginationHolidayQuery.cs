namespace Attendance.Application.CQRS.Query.HolidayQuery.FilterAndPaginationHoliday
{
    public sealed record FilterAndPaginationHolidayQuery(
        string? name,
        DateOnly? date,
        DateOnly? Maxdate,
        DateOnly? Mindate,
        bool? isRecurring,
        bool? isActive,
        bool? isPaid,
        int Page =1 ,
        int PageSize = 10) : IRequest<ResultT<PagedResult<GetHoliday>>>;
}
