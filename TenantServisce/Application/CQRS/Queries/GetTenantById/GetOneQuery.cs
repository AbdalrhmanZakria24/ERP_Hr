
public sealed record GetOneQuery(Guid publicId) : IRequest<ResultT<GetTenantDto>>;