namespace Attendance.Application.CQRS.Command.ShiftAssignmentCommand.CreateShiftAssignment
{
    public sealed record CreateShiftAssignmentCommand(Guid employeeId,
        Guid shiftId,
        DateOnly fromDate,
        DateOnly? toDate) : IRequest<ResultT<Guid>>;
}
