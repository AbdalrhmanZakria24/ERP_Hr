namespace Attendance.Application.CQRS.Command.ShiftCommand.UpdateShift
{
    public class UpdateShiftValidator :AbstractValidator<UpdateShiftCommand>
    {
        public UpdateShiftValidator()
        {
            RuleFor(c => c.Name)
                .MaximumLength(100);

            RuleFor(c => c.ShiftId)
                .NotEmpty();

            RuleFor(c => c.GracePeriodMinutes)
                .GreaterThanOrEqualTo(0)
                .When(c => c.GracePeriodMinutes.HasValue);
            RuleFor(c => c.BreakMinutes)
                .GreaterThanOrEqualTo(0)
                .When(c => c.BreakMinutes.HasValue);
        }
    }
}
