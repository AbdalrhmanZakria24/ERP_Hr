namespace Attendance.Application.CQRS.Command.HolidayCommand.DeactiveHoliday
{
    public sealed record DeactiveHolidayCommand(Guid HolidayId) : IRequest<ResultT<Guid>>;
}
