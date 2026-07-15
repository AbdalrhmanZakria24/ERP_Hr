namespace Attendance.Domain.Entities
{
    public class ShiftAssignment :AuditableEntity
    {
        protected ShiftAssignment()
        { 
        }
        public ShiftAssignment(int employeeId, int shiftId, DateOnly fromDate, DateOnly? toDate, Guid tenantId)
        {
            EmployeeId = employeeId;
            ShiftId = shiftId;
            FromDate = fromDate;
            ToDate = toDate;
            TenantId = tenantId;
        }

        public int EmployeeId { get;  private set; }

        public int ShiftId { get;  private set; }

        public DateOnly FromDate { get;  private set; }

        public DateOnly? ToDate { get;  private set; }

        public Guid TenantId { get;  private set; }
        public Shift Shift { get; set; } = default!;
    }
}
