namespace Leave.Application.DTOS.LeaveTypeDTO
{
    public class UpdateLeaveTypeDTO
    {
        public string? Name { get;  set; } = default!;

        public int? DefaultDays { get;  set; }

        public bool? IsPaid { get;  set; }

        public bool? RequiresApproval { get;  set; }
    }
}
