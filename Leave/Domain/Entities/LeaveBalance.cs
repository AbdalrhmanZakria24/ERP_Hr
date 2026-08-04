namespace Leave.Domain.Entities
{
    public class LeaveBalance : AuditableEntity
    {
        public LeaveBalance(Guid employeeId, int leaveTypeId, int totalDays,
            int usedDays, int year, Guid tenantId)
        {
            EmployeeId = employeeId;
            LeaveTypeId = leaveTypeId;
            TotalDays = totalDays;
            UsedDays = usedDays;
            Year = year;
            TenantId = tenantId;
        }
        public void Update(
            int? usedDays, int? year)
        {

            if (usedDays is not null)
            {
                if (usedDays > TotalDays)
                    throw new Exception("Used days cannot exceed total days.");

                UsedDays = usedDays.Value;
            }


            if (year is not null)
                Year = year.Value;
        }

        protected LeaveBalance()
        {  
        }

        public Guid EmployeeId { get; private set; }

        public int LeaveTypeId { get; private set; }

        public int TotalDays { get; private set; }

        public int UsedDays { get; private set; }

        public int RemainingDays  => TotalDays - UsedDays;

        public int Year { get; private set; }

        public Guid TenantId { get; private set; }

        public LeaveType LeaveType { get; private set; } = default!;

        public void AssigenmentUsedDays(int days) => UsedDays += days;
            
    }
}
