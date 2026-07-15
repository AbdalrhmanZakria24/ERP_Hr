
public sealed record DeleteTenantCommand(
    Guid TenantId
    ) : IRequest<ResultT<Guid>>;