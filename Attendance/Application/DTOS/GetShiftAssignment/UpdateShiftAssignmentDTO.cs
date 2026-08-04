namespace Attendance.Application.DTOS.GetShiftAssignment
{
    public class UpdateShiftAssignmentDTO
    {
        public Guid? EmployeeId { get;  set; }

        public Guid?ShiftId { get;  set; }

        public DateOnly? FromDate { get;  set; }

        public DateOnly? ToDate { get;  set; }
    }
}
