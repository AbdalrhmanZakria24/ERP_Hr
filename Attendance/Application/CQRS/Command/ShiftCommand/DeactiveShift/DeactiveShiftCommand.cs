namespace Attendance.Application.CQRS.Command.ShiftCommand.DeactiveShift
{
    public sealed record DeactiveShiftCommand(Guid ShiftId) : IRequest<ResultT<Guid>>;
}
