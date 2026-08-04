namespace Attendance.Application.CQRS.Command.ShiftCommand.UpdateShift
{
    public sealed record UpdateShiftCommand(Guid ShiftId,
        string? Name,
        TimeOnly? StartTime,
        TimeOnly? EndTime,
        int? GracePeriodMinutes,
        int? BreakMinutes,
        bool? IsNightShift) : IRequest<ResultT<Guid>>;
}
