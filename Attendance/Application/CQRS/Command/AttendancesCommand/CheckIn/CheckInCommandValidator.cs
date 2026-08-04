namespace Attendance.Application.CQRS.Command.AttendancesCommand.CheckIn
{
    public class CheckInCommandValidator :AbstractValidator<CheckInCommand>
    {
        public CheckInCommandValidator()
        {
            RuleFor(c => c.employeeId)
                .NotEmpty();

            RuleFor(c => c.shiftId)
                .NotEmpty();
        }
    }
}
