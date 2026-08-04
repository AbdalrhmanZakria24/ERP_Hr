namespace Attendance.Application.CQRS.Command.AttendancesCommand.CheckOut
{
    public class CheckOutCommandValidator :AbstractValidator<CheckOutCommand>
    {
        public CheckOutCommandValidator()
        {
            RuleFor(c => c.employeeId)
                .NotEmpty();

            RuleFor(c => c.shiftId)
                .NotEmpty();
        }
    }
}
