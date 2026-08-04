namespace Attendance.Application.CQRS.Command.HolidayCommand.ActiveHoliday
{
    public class ActiveHolidayValidator :AbstractValidator<ActiveHolidayCommand>
    {
        public ActiveHolidayValidator()
        {
            RuleFor(c => c.HolidayId)
                .NotEmpty();
        }
    }
}
