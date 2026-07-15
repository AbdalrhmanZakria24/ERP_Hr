using MediatR;

public sealed record GetAllTenantQuery() : IRequest<ResultT<IReadOnlyList<GetTenantDto>>>;