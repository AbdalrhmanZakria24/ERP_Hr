namespace Attendance.Application.CQRS.Command.ShiftCommand.DeactiveShift
{
    public class ActiveShiftValidator :AbstractValidator<DeactiveShiftCommand>
    {
        public ActiveShiftValidator()
        {
            RuleFor(c => c.ShiftId)
                .NotEmpty();
        }
    }
}
