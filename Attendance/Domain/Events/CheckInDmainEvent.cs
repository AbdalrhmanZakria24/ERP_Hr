using Kernel.SharedKernel.Events;

namespace Attendance.Domain.Events
{
    public sealed record CheckInDmainEvent(Guid employeeId,
        DateTime? checkIn,
        int shiftId,
        Guid tenantId) : IDomainEvent;
}
