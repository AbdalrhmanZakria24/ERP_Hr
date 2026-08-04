namespace Attendance.Application.CQRS.Command.HolidayCommand.DeactiveHoliday
{
    public class DeactiveHolidayValidator : AbstractValidator<DeactiveHolidayCommand>
    {
        public DeactiveHolidayValidator()
        {
            RuleFor(c => c.HolidayId)
                .NotEmpty();
        }
    }
}
