using Attendance.Application.DTOS.CheckOut;

namespace Attendance.Application.CQRS.Command.AttendancesCommand.CheckOut
{
    public sealed record CheckOutCommand(Guid employeeId,
    Guid shiftId,
    string? DeviceId,
    string? Notes
    ) : IRequest<ResultT<CheckOutResponse>>;
}
