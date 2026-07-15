namespace Attendance.Application.CQRS.Command.ShiftCommand.DeactiveShift
{
    public class DeactiveShiftValidator :AbstractValidator<DeactiveShiftCommand>
    {
        public DeactiveShiftValidator()
        {
            RuleFor(c => c.ShiftId)
                .NotEmpty();
        }
    }
}
