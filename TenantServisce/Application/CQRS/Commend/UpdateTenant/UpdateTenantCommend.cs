
public sealed record UpdateTenantCommand(
    Guid tenantId,
    string? Name,
    string? Code,
    string? LogoUrl
    ) : IRequest<ResultT<Guid>>;