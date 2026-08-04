namespace Attendance.Domain.Entities
{
    public class Weekend :AuditableEntity
    {
        protected Weekend()
        {       
        }
        public Weekend(DayOfWeek day, Guid tenantId)
        {
            Day = day;
            TenantId = tenantId;
        }
        public void Update(DayOfWeek? day)
        {
            if(day is not null)
                Day = day.Value;
        }

        public DayOfWeek Day { get;  private set; }
        public Guid TenantId { get;  private set; }
    }
}
