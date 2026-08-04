namespace Attendance.Domain.Entities
{
    public class ShiftAssignment :AuditableEntity
    {
        protected ShiftAssignment()
        { 
        }
        public ShiftAssignment(Guid employeeId, int shiftId, DateOnly fromDate, DateOnly? toDate, Guid tenantId)
        {
            EmployeeId = employeeId;
            ShiftId = shiftId;
            FromDate = fromDate;
            ToDate = toDate;
            TenantId = tenantId;
            if(toDate is not null)
            {
                if (toDate <= fromDate)
                    throw new ArgumentException("FromDate must be earlier than ToDate.");
            }
        }

        public void Update(Guid? employeeId, int? shiftId, DateOnly? fromDate, DateOnly? toDate)
        {
            if(employeeId is not null)
                EmployeeId = employeeId.Value;

            if(shiftId is not null)
                ShiftId = shiftId.Value;
            if(fromDate is not null)
                FromDate = fromDate.Value;
            if (toDate is not null)
            {
                if (toDate <= fromDate)
                    throw new ArgumentException("FromDate must be earlier than ToDate.");
            }

            if (toDate is not null)
                ToDate = toDate;

            
        }

        public Guid EmployeeId { get;  private set; }

        public int ShiftId { get;  private set; }

        public DateOnly FromDate { get; private set; }

        public DateOnly? ToDate { get;  private set; }

        public Guid TenantId { get;  private set; }
        public Shift Shift { get; set; } = default!;
    }
}
