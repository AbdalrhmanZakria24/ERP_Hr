namespace Attendance.Application.CQRS.Command.ShiftCommand.UpdateShift
{
    public sealed record DeactiveShiftCommand(Guid ShiftId,
        string? Name,
        TimeOnly? StartTime,
        TimeOnly? EndTime,
        int? GracePeriodMinutes,
        int? BreakMinutes,
        bool? IsNightShift) : IRequest<ResultT<Guid>>;
}
