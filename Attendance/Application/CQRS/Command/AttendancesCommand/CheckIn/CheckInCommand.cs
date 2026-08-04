namespace Attendance.Application.CQRS.Command.AttendancesCommand.CheckIn
{
    public sealed record CheckInCommand(Guid employeeId,
    Guid shiftId,
    string? DeviceId,
    string? Notes
    ) : IRequest<ResultT<Guid>>;
}
