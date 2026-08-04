namespace Attendance.Application.DTOS.GetShift
{
    public class GetOneShift
    {
        public Guid PublicId { get; set; }
        public string Name { get;  set; } = default!;
        public TimeOnly StartTime { get;  set; }
        public TimeOnly EndTime { get;  set; }
        public int GracePeriodMinutes { get;  set; }
        public int BreakMinutes { get;  set; }
        public bool IsNightShift { get;  set; }
        public bool IsActive { get;  set; }
    }
}
