namespace Attendance.Application.CQRS.Command.ShiftAssignmentCommand.UpdateShiftAssignment
{
    public sealed record UpdateShiftAssignmentCommand(Guid ShiftAssignmentId,
        Guid? employeeId,
        Guid? shiftId,
        DateOnly? fromDate,
        DateOnly? toDate) : IRequest<ResultT<Guid>>;
}
