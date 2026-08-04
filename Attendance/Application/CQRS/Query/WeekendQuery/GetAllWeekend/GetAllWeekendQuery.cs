namespace Attendance.Application.CQRS.Query.WeekendQuery.GetAllWeekend
{
    public sealed record GetAllWeekendQuery() : IRequest<ResultT<IReadOnlyList<GetWeekend>>>;
}
