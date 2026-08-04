namespace Attendance.Application.CQRS.Query.ShiftAssignmentQuery.GetByIdShiftAssignment
{
    public sealed record GetOneShiftAssignmentQuey(Guid shiftAssignmentId) 
        : IRequest<ResultT<GetOneShiftAssignment>>;
}
