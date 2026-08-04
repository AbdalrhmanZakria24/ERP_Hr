namespace Attendance.Application.CQRS.Query.AttendanceQuey.GetOneForEditAttenadnce
{
    public sealed record GetByIdAttendanceForEditQuery(Guid attendanceId) : IRequest<ResultT<GetOne>>;
}
