using Kernel.SharedKernel.Events;

public sealed record EmployeeCreatedDomainEvent(
    Guid EmployeeId,
    Guid TenantId,
    string FirstName,
    string LastName
) : IDomainEvent;