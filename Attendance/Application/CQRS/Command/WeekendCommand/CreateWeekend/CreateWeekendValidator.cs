namespace Attendance.Application.CQRS.Command.WeekendyCommand.CreateWeekendy
{
    public class CreateWeekendValidator :AbstractValidator<CrateWeekendCommand>
    {
        public CreateWeekendValidator()
        {
            RuleFor(c => c.day)
                .IsInEnum();
        }
    }
}
