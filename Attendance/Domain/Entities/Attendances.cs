using Attendance.Domain.Events;

namespace Attendance.Domain.Entities
{
    public class Attendances : AuditableEntity
    {
        protected Attendances()
        {

        }
        public Attendances(Guid employeeId, int shiftId, Guid tenantId, DateOnly attendanceDate,
            DateTime? checkIn,DateTime? checkOut, TimeOnly startTime, TimeOnly endTime,
            int breakMinutes, int gracePeriodMinutes, AttendanceStatus status, string? notes,
            string? deviceId)
        {
            EmployeeId = employeeId;
            ShiftId = shiftId;
            TenantId = tenantId;
            AttendanceDate = attendanceDate;

            CheckIn = checkIn;
            CheckOut = checkOut;

            StartTime = startTime;
            EndTime = endTime;
            BreakMinutes = breakMinutes;
            GracePeriodMinutes = gracePeriodMinutes;

            Status = status;
            Notes = notes;
            DeviceId = deviceId;

            if(checkIn is not null)
            {
                RaiseDomainEvent(new CheckInDmainEvent(employeeId,
                    checkIn,
                    shiftId,
                    tenantId));
            }
        }
       
        public Guid EmployeeId { get; private set; }
        public int ShiftId { get; private set; }
        public Guid TenantId { get; private set; }
        public DateOnly AttendanceDate { get; private set; }
        public DateTime? CheckIn { get; private set; }
        public DateTime? CheckOut { get; private set; }
        public TimeOnly StartTime { get; private set; }
        public TimeOnly EndTime { get; private set; }
        public int BreakMinutes { get; private set; }
        public string? DeviceId { get; private set; }
        public int GracePeriodMinutes { get; private set; }
        public int WorkedMinutes { get; private set; }
        public int LateMinutes { get; private set; }
        public int OvertimeMinutes { get; private set; }
        public int EarlyLeaveMinutes { get; private set; }
        public AttendanceStatus Status { get; private set; }
        public bool IsAutoClosed { get; private set; } = false;
        public bool IsManual { get; private set; } = false;
        public string? Notes { get; private set; }
        public Shift Shift { get; private set; } = default!;

        public void AssignmentShiftId(int shiftId) => ShiftId = shiftId;
        public void AssignmentCheckOut(DateTime chechOut) => CheckOut = chechOut;
        public void AssignmentData(DateOnly date) => AttendanceDate = date;
        public void AssignmentStartTime(TimeOnly start) => StartTime = start;
        public void AssignmentEndTime(TimeOnly end) => EndTime = end;
        public void AssignmentCheckIn(DateTime checkIn) => CheckIn = checkIn;
        public void AssignmentNotes(string notes) => Notes = notes;
        public void AssignmentDeviceId(string deviceId) => DeviceId = deviceId;
        public void AssignmentStatus(AttendanceStatus status) => Status= status;
        public void AssignmentGracePeriodMinutes(int GracePeriod) => GracePeriodMinutes = GracePeriod;
        public void AssignmentBreakMinutes(int breakMinutes) => BreakMinutes = breakMinutes;
        public void ActiveIsManual() => IsManual = true;
        public void AssignmentWorkedMinutes(DateTime checkIn, DateTime checkOut)
        {
            WorkedMinutes = (int)(checkOut - checkIn).TotalMinutes - BreakMinutes;

            if (WorkedMinutes < 0)
                WorkedMinutes = 0;
        }


        public void AssignmentLateMinutes()
        {
            if (CheckIn is null)
                return;

            var shiftStart = CheckIn.Value.Date + StartTime.ToTimeSpan();
            var allowTime = shiftStart.AddMinutes(GracePeriodMinutes);

            LateMinutes = CheckIn > allowTime ?
                (int)(CheckIn.Value - allowTime).TotalMinutes : 0;
        }

        public void AssignmentOvertimeMinutes()
        {
            if (CheckOut is null)
                return;
            var shiftEnd = CheckOut.Value.Date + EndTime.ToTimeSpan();

            OvertimeMinutes = CheckOut > shiftEnd ?
                (int)(CheckOut.Value - shiftEnd).TotalMinutes : 0;
        }

        public void AssignmentEarlyLeaveMinutes()
        {
            if (CheckOut is null)
                return;
            var shiftEnd = CheckOut.Value.Date + EndTime.ToTimeSpan();

            EarlyLeaveMinutes = CheckOut < shiftEnd ?
                (int)(shiftEnd - CheckOut.Value).TotalMinutes : 0;
        }

        public void CalculateAttendance()
        {
            if (CheckIn is null || CheckOut is null)
                return;

            AssignmentWorkedMinutes(CheckIn.Value, CheckOut.Value);
            AssignmentLateMinutes();
            AssignmentOvertimeMinutes();
            AssignmentEarlyLeaveMinutes();
        }

        public void Recalculate()
        {
            AssignmentLateMinutes();

            if (CheckIn is not null && CheckOut is not null)
            {
                CalculateAttendance();
            }
        }

        public void CompleteAttendance(DateTime checkOut)
        {
            CheckOut = checkOut;
            Status = AttendanceStatus.Completed;

            CalculateAttendance();

            RaiseDomainEvent(new CheckOutDomainEvent(
                EmployeeId,
                TenantId,
                ShiftId,
                CheckOut!.Value,
                WorkedMinutes,
                LateMinutes,
                OvertimeMinutes,
                EarlyLeaveMinutes));
        }
    }
}
