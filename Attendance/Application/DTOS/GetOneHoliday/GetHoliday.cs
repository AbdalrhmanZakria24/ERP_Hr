namespace Attendance.Application.DTOS.GetOneHoliday
{
    public class GetHoliday
    {
        public Guid PublicId { get; set; }
        public string Name { get;  set; } = default!;
        public DateOnly Date { get;  set; }
        public bool IsRecurring { get;  set; }
        public bool IsPaid { get;  set; }
        public bool IsActive { get;  set; } 
    }
}
