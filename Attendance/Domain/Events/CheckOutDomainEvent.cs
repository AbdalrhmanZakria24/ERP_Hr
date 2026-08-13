using Kernel.SharedKernel.Events;

namespace Attendance.Domain.Events
{
    public sealed record CheckOutDomainEvent(Guid employeeId,
        Guid tenantId,
        int shiftId,
        DateTime? checkOut,
        int WorkedMinutes,
        int LateMinutes,
        int OvertimeMinutes,
        int EarlyLeaveMinutes) : IDomainEvent;
}
