namespace Attendance.Application.CQRS.Command.HolidayCommand.ActiveHoliday
{
    public sealed record ActiveHolidayCommand(Guid HolidayId) : IRequest<ResultT<Guid>>;
}
