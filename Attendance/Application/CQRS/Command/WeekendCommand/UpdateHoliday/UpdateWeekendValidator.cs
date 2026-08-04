namespace Attendance.Application.CQRS.Command.WeekendCommand.UpdateWeekend
{
    public class UpdateWeekendValidator : AbstractValidator<UpdateWeekendCommand>
    {
        public UpdateWeekendValidator()
        {
            RuleFor(x => x.WeekendId)
                .NotEmpty();
            When(x => x.day.HasValue, () =>
            {
                RuleFor(c => c.day)
                .IsInEnum();
            });

        }
    }
}
