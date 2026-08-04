namespace Attendance.Application.CQRS.Command.ShiftCommand.CreateShift
{
    public sealed record CreateShiftCommand(
        string Name,
        TimeOnly StartTime,
        TimeOnly EndTime,
        int GracePeriodMinutes,
        int BreakMinutes,
        bool IsNightShift) : IRequest<ResultT<Guid>>;
}
