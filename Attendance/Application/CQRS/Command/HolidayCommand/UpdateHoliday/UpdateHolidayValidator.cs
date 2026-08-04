namespace Attendance.Application.CQRS.Command.HolidayCommand.UpdateHoliday
{
    public class UpdateWeekendValidator : AbstractValidator<UpdateHolidayCommand>
    {
        public UpdateWeekendValidator()
        {
            RuleFor(c => c.name)
                .MaximumLength(100);

            RuleFor(c => c.HolidayId)
                .NotEmpty();
        }
    }
}
