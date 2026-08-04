namespace Leave.Application.DTOS.LeaveBalanceDTO
{
    public class GetLeaveBalance
    {
        public Guid PublicId { get; set; }
        public Guid EmployeeId { get;  set; }

        public Guid PublicLeaveTypeId { get;  set; }

        public int TotalDays { get;  set; }

        public int UsedDays { get;  set; }

        public int RemainingDays {  get; set; }

        public int Year { get;  set; }
    }
}
