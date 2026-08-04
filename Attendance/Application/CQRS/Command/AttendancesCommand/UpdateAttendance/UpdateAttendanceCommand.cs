namespace Attendance.Application.CQRS.Command.AttendancesCommand.UpdateAttendance
{
    public sealed record UpdateAttendanceCommand(Guid attendanceId,
        Guid? shiftId,
        DateOnly? attendanceDate,
        DateTime? checkIn,
        DateTime? checkOut,
        AttendanceStatus? status,
        string? notes,
        string? deviceId) : IRequest<ResultT<CheckOutResponse>>;
}
