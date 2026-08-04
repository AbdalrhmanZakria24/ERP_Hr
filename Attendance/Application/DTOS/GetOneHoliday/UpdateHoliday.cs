namespace Attendance.Application.DTOS.GetOneHoliday
{
    public class UpdateHoliday
    {
        public string? Name { get;  set; } = default!;
        public DateOnly? Date { get;  set; }
        public bool? IsRecurring { get;  set; }
        public bool? IsPaid { get;  set; }
    }
}
