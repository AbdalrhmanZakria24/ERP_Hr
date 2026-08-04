namespace Attendance.Application.DTOS.GetAttendance
{
    public class UPdateAttendanceDto
    {
        public Guid? ShiftId { get;  set; }
        public DateOnly? AttendanceDate { get;  set; }
        public DateTime? CheckIn { get;  set; }
        public DateTime? CheckOut { get;  set; }
        public AttendanceStatus? Status { get;  set; }
        public string? Notes { get;  set; }
        public string? DeviceId { get;  set; }
    }
}
