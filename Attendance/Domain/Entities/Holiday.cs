namespace Attendance.Domain.Entities
{
    public class Holiday :AuditableEntity
    {
        protected Holiday()
        { 
        }
        public Holiday(string name, DateOnly date, bool isRecurring, Guid tenantId)
        {
            Name = name;
            Date = date;
            IsRecurring = isRecurring;
            TenantId = tenantId;
        }

        public string Name { get;  private set; } = default!;
        public DateOnly Date { get;  private set; }
        public bool IsRecurring { get;  private set; }
        public Guid TenantId { get;  private set; }
        public bool IsPaid { get; set; }
    }
}
