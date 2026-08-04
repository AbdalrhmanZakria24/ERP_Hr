namespace Shift.Application.CQRS.Query.ShiftQuery.FilterAndPaginationShift
{
    public sealed record FilterShiftQuery(
        string? Name,
        TimeOnly? StartTime,
        TimeOnly? EndTime,
        bool? IsActive,
        bool? IsNightShift,

        int? MinBreakMinutes,
        int? MaxBreakMinutes,

        int? MinGracePeriodMinutes,
        int? MaxGracePeriodMinutes,

        int PageNumber = 1,
        int PageSize = 10) : IRequest<ResultT<PagedResult<GetOneShift>>>;
}
