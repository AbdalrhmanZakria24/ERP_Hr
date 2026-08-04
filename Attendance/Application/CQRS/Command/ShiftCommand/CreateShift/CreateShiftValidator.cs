namespace Attendance.Application.CQRS.Command.ShiftCommand.CreateShift
{
    public class UpdateShiftValidator :AbstractValidator<CreateShiftCommand>
    {
        public UpdateShiftValidator()
        {
            RuleFor(c => c.Name)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(c => c.StartTime)
                .NotEmpty();
            RuleFor(c => c.EndTime)
                .NotEmpty();
            RuleFor(c => c.GracePeriodMinutes)
                .GreaterThanOrEqualTo(0);
            RuleFor(c => c.BreakMinutes)
                .GreaterThanOrEqualTo(0);

            RuleFor(x => x)
                .Must(x => x.IsNightShift || x.EndTime > x.StartTime)
                .WithMessage("End time must be greater than start time for day shifts.");
        }
    }
}
