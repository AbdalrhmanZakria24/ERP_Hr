namespace Attendance.Application.CQRS.Query.AttendanceQuey.GetAllAttendance
{
    public sealed record GetAllAttendanceQuery() : IRequest<ResultT<IList<GetOne>>>;
}
