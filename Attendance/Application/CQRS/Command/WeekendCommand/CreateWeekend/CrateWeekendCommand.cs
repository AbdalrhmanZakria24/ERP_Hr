namespace Attendance.Application.CQRS.Command.WeekendCommand.CreateWeekend
{
    public sealed record CrateWeekendCommand(DayOfWeek day) : IRequest<ResultT<Guid>>;
}
