namespace Attendance.Application.CQRS.Command.WeekendCommand.UpdateWeekend
{
    public sealed record UpdateWeekendCommand(Guid WeekendId, DayOfWeek? day) : IRequest<ResultT<Guid>>;
}
