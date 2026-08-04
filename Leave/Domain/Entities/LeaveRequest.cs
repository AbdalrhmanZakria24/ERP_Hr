namespace Leave.Domain.Entities
{
    public class LeaveRequest : AuditableEntity
    {
        public LeaveRequest(Guid employeeId, int leaveTypeId, DateOnly startDate,
            DateOnly endDate, string? reason, Guid tenantId)
        {
            EmployeeId = employeeId;
            LeaveTypeId = leaveTypeId;
            if (endDate < startDate)
                throw new Exception("End date must be greater than or equal to start date.");
            StartDate = startDate;
            EndDate = endDate;
            Reason = reason;
            RequestedAt = DateTime.UtcNow;
            TenantId = tenantId;
            NumberOfDays = EndDate.DayNumber - StartDate.DayNumber + 1;
        }
        public void Update(int? leaveTypeId, DateOnly? startDate,
            DateOnly? endDate, string? reason)
        {
            if (leaveTypeId is not null)
                LeaveTypeId = leaveTypeId.Value;

            if (endDate.HasValue)
            {
                if (endDate < startDate)
                    throw new Exception("End date must be greater than or equal to start date.");

            }

            if (startDate.HasValue)
                StartDate = startDate.Value;

            if (endDate.HasValue)
                EndDate = endDate.Value;
            Reason = reason;
            NumberOfDays = EndDate.DayNumber - StartDate.DayNumber + 1;
        }
        protected LeaveRequest()
        {
        }
        public Guid EmployeeId { get; private set; }

        public int LeaveTypeId { get; private set; }

        public DateOnly StartDate { get; private set; }

        public DateOnly EndDate { get; private set; }

        public int NumberOfDays { get; private set; }

        public string? Reason { get; private set; }

        public LeaveRequestStatus Status { get; private set; } = LeaveRequestStatus.Pending;

        public DateTime RequestedAt { get; private set; }

        public DateTime? ApprovedAt { get; private set; }

        public string? ApprovedBy { get; private set; }

        public Guid TenantId { get; private set; }

        public LeaveType LeaveType { get; private set; } = default!;
        public ICollection<LeaveApprovalHistory> leaveApprovalHistories { get; private set; } = new List<LeaveApprovalHistory>();

        public void UpdateStatus(LeaveRequestStatus status, string approvedBy)
        {
            Status = status;
            ApprovedBy = approvedBy;
            ApprovedAt = DateTime.UtcNow;
        }

    }
}
