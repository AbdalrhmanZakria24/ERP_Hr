namespace Attendance.Application.DTOS.GetOneWeekend
{
    public class GetWeekend
    {
        public Guid PublicId { get; set; }
        public DayOfWeek Day { get;  set; }
    }
}
