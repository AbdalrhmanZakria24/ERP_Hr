namespace Attendance.Application.CQRS.Command.AttendancesCommand.UpdateAttendance
{
    public class UpdateAttendanceCommandValidator :AbstractValidator<UpdateAttendanceCommand>
    {
        public UpdateAttendanceCommandValidator()
        {
            RuleFor(c => c.attendanceId)
                .NotEmpty();
            When(v => v.checkIn.HasValue && v.checkOut.HasValue, () =>
            {
                RuleFor(c => c.checkOut)
                .GreaterThan(c => c.checkIn)
                .WithMessage("CheckOut must be greater than CheckIn.");
                    
            });
        }
    }
}
