namespace Attendance.Application.CQRS.Command.HolidayCommand.CreateHoliday
{
    public class CreateWeekendValidator :AbstractValidator<CreateHolidayCommand>
    {
        public CreateWeekendValidator()
        {
            RuleFor(c => c.name)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(c => c.date)
                .NotEmpty();
        }
    }
}
