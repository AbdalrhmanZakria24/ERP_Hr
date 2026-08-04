namespace Leave.Domain.Entities
{
    public class LeaveApprovalHistory :AuditableEntity
    {
        public LeaveApprovalHistory(int leaveRequestId, string actionBy, LeaveRequestStatus status,
            string? notes, Guid tenantId)
        {
            LeaveRequestId = leaveRequestId;
            ActionBy = actionBy;
            Status = status;
            Notes = notes;
            ActionDate = DateTime.UtcNow;
            TenantId = tenantId;
        }
        protected LeaveApprovalHistory()
        {
        }

        public int LeaveRequestId { get; private set; }

        public string ActionBy { get; private set; } = string.Empty;

        public LeaveRequestStatus Status { get; private set; }

        public string? Notes { get; private set; }

        public DateTime ActionDate { get; private set; }

        public Guid TenantId { get; private set; }
        public LeaveRequest LeaveRequest { get; private set; } = default!;

    }
}
