namespace Attendance.Application.DTOS.CheckOut
{
    public class CheckOutResponse
    {
        public CheckOutResponse(DateTime? checkIn, DateTime? checkOut, int gracePeriodMinutes,
            int workedMinutes, int lateMinutes, int overtimeMinutes, int earlyLeaveMinutes, DateOnly attendanceDate)
        {
            CheckIn = checkIn;
            CheckOut = checkOut;
            GracePeriodMinutes = gracePeriodMinutes;
            WorkedMinutes = workedMinutes;
            LateMinutes = lateMinutes;
            OvertimeMinutes = overtimeMinutes;
            EarlyLeaveMinutes = earlyLeaveMinutes;
            AttendanceDate = attendanceDate;
        }

        public DateTime? CheckIn { get;  set; }
        public DateTime? CheckOut { get;  set; }
        public int GracePeriodMinutes { get;  set; }
        public int WorkedMinutes { get;  set; }
        public int LateMinutes { get;  set; }
        public int OvertimeMinutes { get;  set; }
        public int EarlyLeaveMinutes { get;  set; }
        public DateOnly AttendanceDate { get;  set; }
    }
}
