namespace Attendance.Application.CQRS.Query.HolidayQuery.GetByIdHoliday
{
    public sealed record GetByIdHolidayQuery(Guid holidayId) : IRequest<ResultT<GetHoliday>>;
}
