namespace Leave.Domain.Entities
{
    public class LeaveType :AuditableEntity
    {
        public string Name { get; private set; } = default!;

        public int DefaultDays { get; private set; }

        public bool IsPaid { get; private set; }

        public bool RequiresApproval { get; private set; }

        public bool IsActive { get; private set; } = true;

        public Guid TenantId { get; private set; }

        public ICollection<LeaveBalance> LeaveBalances { get; set; } = new List<LeaveBalance>();

        public ICollection<LeaveRequest> LeaveRequests { get; set; } =new List<LeaveRequest>();

        public LeaveType(string name, int defaultDays, bool isPaid, bool requiresApproval,
            Guid tenantId)
        {
            Name = name;
            DefaultDays = defaultDays;
            IsPaid = isPaid;
            RequiresApproval = requiresApproval;
            TenantId = tenantId;
        }
        public void Update(string? name, int? defaultDays, bool? isPaid, bool? requiresApproval)
        {
            if(!string.IsNullOrEmpty(name)) 
                Name = name.Trim();

            if(defaultDays is not null)
                DefaultDays = defaultDays.Value;

            if(isPaid is not null)
                IsPaid = isPaid.Value;

            if (requiresApproval is not null)
                RequiresApproval = requiresApproval.Value;
        }
        protected LeaveType()
        { 
        }
        public void Activate()
        {
            IsActive = true;
        }

        public void Deactivate()
        {
            IsActive = false;
        }
    }
}
