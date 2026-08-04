using BuildingBlocks.Messaging.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace BuildingBlocks.Messaging.Contracts.Employee.CreateEmployee
{
    public sealed record EmployeeCreatedIntegrationEvent(Guid EmployeeId,
    Guid TenantId,
    string FirstName,
    string LastName)
    : IntegrationEvent;
}
