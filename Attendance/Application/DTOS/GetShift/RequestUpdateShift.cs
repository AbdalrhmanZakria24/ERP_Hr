namespace Attendance.Application.DTOS.GetShift
{
    public class RequestUpdateShift
    {
        public string? Name { get;  set; } = default!;
        public TimeOnly? StartTime { get;  set; }
        public TimeOnly? EndTime { get;  set; }
        public int? GracePeriodMinutes { get;  set; }
        public int? BreakMinutes { get;  set; }
        public bool? IsNightShift { get;  set; }
    }
}
