namespace Leave.Application.DTOS.LeaveTypeDTO
{
    public class GetLeaveType
    {
        public Guid PublicId { get; set; }
        public string Name { get;  set; } = default!;

        public int DefaultDays { get;  set; }

        public bool IsPaid { get;  set; }

        public bool RequiresApproval { get;  set; }

        public bool IsActive { get;  set; } 
    }
}
