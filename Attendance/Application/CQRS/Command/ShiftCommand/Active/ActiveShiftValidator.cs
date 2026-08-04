namespace Attendance.Application.CQRS.Command.ShiftCommand.Active
{
    public class ActiveShiftValidator :AbstractValidator<ActiveShiftCommand>
    {
        public ActiveShiftValidator()
        {
            RuleFor(c => c.ShiftId)
                .NotEmpty();
        }
    }
}
