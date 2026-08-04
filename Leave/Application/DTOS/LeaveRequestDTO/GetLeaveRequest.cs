namespace Leave.Application.DTOS.LeaveRequestDTO
{
    public class GetLeaveRequest
    {
        public Guid EmployeeId { get;  set; }

        public Guid PublicLeaveTypeId { get;  set; }

        public DateOnly StartDate { get;  set; }

        public DateOnly EndDate { get;  set; }

        public int NumberOfDays { get;  set; }

        public string? Reason { get;  set; }

        public LeaveRequestStatus Status { get;  set; } 

        public DateTime RequestedAt { get;  set; }

        public DateTime? ApprovedAt { get;  set; }

        public string? ApprovedBy { get;  set; }
    }
}
