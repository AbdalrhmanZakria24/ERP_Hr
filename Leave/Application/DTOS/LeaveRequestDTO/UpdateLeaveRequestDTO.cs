namespace Leave.Application.DTOS.LeaveRequestDTO
{
    public class UpdateLeaveRequestDTO
    {
        public Guid? LeaveTypeId { get;  set; }
        public DateOnly? StartDate { get;  set; }

        public DateOnly? EndDate { get;  set; }

        public string? Reason { get;  set; }
    }
}
