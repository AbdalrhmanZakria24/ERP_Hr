using BuildingBlocks.Messaging.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace BuildingBlocks.Messaging.Contracts.Employee.Tenant
{
    public sealed record TenantCreatedIntegrationEvent(Guid tenatnId,
        string code,
        string name) : IntegrationEvent;
}
