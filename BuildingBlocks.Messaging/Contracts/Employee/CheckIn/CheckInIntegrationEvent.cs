using BuildingBlocks.Messaging.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace BuildingBlocks.Messaging.Contracts.Employee.CheckIn
{
    public sealed record CheckInIntegrationEvent(Guid employeeId,
        DateTime? checkIn,
        int shiftId,
        Guid tenantId) : IntegrationEvent;
}
