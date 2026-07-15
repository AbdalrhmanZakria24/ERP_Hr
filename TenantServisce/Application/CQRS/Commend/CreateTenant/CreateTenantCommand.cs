using MediatR;

public sealed record CreateTenantCommend(
    string Name,
    string Code,
    string LogoUrl
    ):IRequest<ResultT<Guid>>;