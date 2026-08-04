namespace Attendance.Application.CQRS.Command.HolidayCommand.CreateHoliday
{
    public sealed record CreateHolidayCommand(
      string name,
      DateOnly date,
      bool isRecurring) : IRequest<ResultT<Guid>>;
}
