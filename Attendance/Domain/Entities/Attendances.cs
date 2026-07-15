namespace Attendance.Domain.Entities
{
    public class Attendances :AuditableEntity
    {
        protected Attendances()
        {

        }
        public Attendances(int employeeId, int shiftId, Guid tenantId, DateOnly attendanceDate, DateTime? checkIn, DateTime? checkOut, TimeOnly startTime, TimeOnly endTime, AttendanceStatus status, string? notes)
        {
            EmployeeId = employeeId;
            ShiftId = shiftId;
            TenantId = tenantId;
            AttendanceDate = attendanceDate;
            CheckIn = checkIn;
            CheckOut = checkOut;
            StartTime = startTime;
            EndTime = endTime;
            Status = status;
            Notes = notes;
        }
        public int EmployeeId { get; private set; }
        public int ShiftId { get;  private set; }
        public Guid TenantId { get;  private set; }
        public DateOnly AttendanceDate { get;  private set; }
        public DateTime? CheckIn { get;  private set; }
        public DateTime? CheckOut { get;  private set; }
        public TimeOnly StartTime { get;  private set; }
        public TimeOnly EndTime { get;  private set; }
        public int BreakMinutes { get; private set; }
        public int GracePeriodMinutes { get;  private set; }
        public int WorkedMinutes { get;  private set; }
        public int LateMinutes { get;  private set; }
        public int OvertimeMinutes { get;  private set; } 
        public int EarlyLeaveMinutes { get;  private set; }
        public AttendanceStatus Status { get;  private set; }
        public string? Notes { get;  private set; }
        public Shift Shift { get;  private set; } = default!;

    }
}
