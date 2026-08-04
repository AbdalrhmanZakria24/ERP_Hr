namespace Attendance.Application.CQRS.Command.ShiftCommand.Active
{
    public sealed record ActiveShiftCommand(Guid ShiftId) : IRequest<ResultT<Guid>>;
}
