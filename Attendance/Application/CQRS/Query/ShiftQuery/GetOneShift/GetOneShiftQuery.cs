namespace Attendance.Application.CQRS.Query.ShiftQuery.GetOneShift
{
    public sealed record GetOneShiftQuery(Guid shiftId) : IRequest<ResultT<DTOS.GetShift.GetOneShift>>;
}
