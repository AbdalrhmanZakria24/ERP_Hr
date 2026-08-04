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
        public void Update(string? name, DateOnly? date, bool? isRecurring, bool? isPaid)
        {
            if(!string.IsNullOrEmpty(name))
                Name = name.Trim();

            if(date is not null)
                Date = date.Value;

            if(isRecurring is not null)
                IsRecurring = isRecurring.Value;


            if(isPaid is not null)
                IsPaid = isPaid.Value;
        }

        public string Name { get;  private set; } = default!;
        public DateOnly Date { get;  private set; }
        public bool IsRecurring { get;  private set; }
        public Guid TenantId { get;  private set; }
        public bool IsPaid { get;private set; }
        public bool IsActive { get; private set; }= true;

        public void Active() => IsActive = true;
        public void Deactive() => IsActive = false;
    }
}
