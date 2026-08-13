using Kernel.SharedKernel.Events;

namespace TenantServisce.Domain.Events
{
    public sealed record TenantDomainEvent(Guid tenatnId,
        string code,
        string name) : IDomainEvent;
}
