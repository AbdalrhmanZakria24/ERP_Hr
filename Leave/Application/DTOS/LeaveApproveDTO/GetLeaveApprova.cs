namespace Leave.Application.DTOS.LeaveApproveDTO
{
    public class GetLeaveApprova
    {
        public Guid PublicId { get; set; }
        public Guid PublicLeaveRequestId { get;  set; }

        public string ActionBy { get;  set; } = string.Empty;

        public LeaveRequestStatus Status { get;  set; }

        public string? Notes { get;  set; }

        public DateTime ActionDate { get;  set; }
    }
}
