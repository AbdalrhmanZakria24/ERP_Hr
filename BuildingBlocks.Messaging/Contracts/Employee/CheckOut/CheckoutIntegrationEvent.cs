using BuildingBlocks.Messaging.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace BuildingBlocks.Messaging.Contracts.Employee.CheckOut
{
    public sealed record CheckoutIntegrationEvent(Guid employeeId,
        Guid tenantId,
        int shiftId,
        DateTime? checkOut,
        int WorkedMinutes,
        int LateMinutes,
        int OvertimeMinutes,
        int EarlyLeaveMinutes) : IntegrationEvent;
}
