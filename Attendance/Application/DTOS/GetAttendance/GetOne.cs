namespace Attendance.Application.DTOS.GetAttendance
{
    public class GetOne
    {
        public Guid EmployeeId { get;  set; }
        public Guid ShiftPublicId { get;  set; }
        public DateOnly AttendanceDate { get;  set; }
        public DateTime? CheckIn { get;  set; }
        public DateTime? CheckOut { get;  set; }
        public int WorkedMinutes { get;  set; }
        public int LateMinutes { get;  set; }
        public int OvertimeMinutes { get;  set; }
        public int EarlyLeaveMinutes { get;  set; }
        public AttendanceStatus Status { get;  set; }
        public bool IsManual { get;  set; }
        public string? Notes { get;  set; }
        public string? DeviceId { get;  set; }
    }
}
