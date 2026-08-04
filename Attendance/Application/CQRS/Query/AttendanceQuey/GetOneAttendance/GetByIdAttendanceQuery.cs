namespace Attendance.Application.CQRS.Query.AttendanceQuey.GetOneAttendance
{
    public sealed record GetByIdAttendanceQuery(Guid attendanceId) : IRequest<ResultT<GetOne>>;
}
