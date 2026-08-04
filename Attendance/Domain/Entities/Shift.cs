namespace Attendance.Domain.Entities
{
    public class Shift :AuditableEntity
    {
        protected Shift()
        { 
        }
        public Shift(string name, TimeOnly startTime, TimeOnly endTime, int gracePeriodMinutes, int breakMinutes, bool isNightShift, Guid tenantId)
        {
            Name = name;
            StartTime = startTime;
            EndTime = endTime;
            GracePeriodMinutes = gracePeriodMinutes;
            BreakMinutes = breakMinutes;
            IsNightShift = isNightShift;
            TenantId = tenantId;

            if (!IsNightShift && EndTime <= StartTime)
                throw new InvalidOperationException(
                    "End time must be after start time for day shifts.");
        }

        public void Update(string? name, TimeOnly? startTime, TimeOnly? endTime, int? gracePeriodMinutes, int? breakMinutes, bool? isNightShift)
        {
            if(!string.IsNullOrEmpty(name))
                Name = name.Trim();
            if(startTime is not null)
                StartTime = startTime.Value;
            if(endTime is not null)
                EndTime = endTime.Value;
            if(gracePeriodMinutes is not null)
                GracePeriodMinutes = gracePeriodMinutes.Value;
            if(breakMinutes is not null)
                BreakMinutes = breakMinutes.Value;
            if(isNightShift is not null)
                IsNightShift = isNightShift.Value;

            if (!IsNightShift && EndTime <= StartTime)
                throw new InvalidOperationException("End time must be after start time for day shifts.");
        }

        public string Name { get;  private set; } = default!;
        public TimeOnly StartTime { get;  private set; }
        public TimeOnly EndTime { get;  private set; }
        public int GracePeriodMinutes { get;  private set; }
        public int BreakMinutes { get;  private set; }
        public bool IsNightShift { get;  private set; }
        public Guid TenantId { get;  private set; }
        public bool IsActive { get;  private set; } = true;
        public ICollection<Attendances> Attendances { get; set; } = default!;
        public ICollection<ShiftAssignment> Assignments { get; set; } = default!;

        public void Deactive() => IsActive = false;
        public void Active() => IsActive = true;
    }
}
