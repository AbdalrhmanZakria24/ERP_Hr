using MediatR;

namespace TenantServisce.Application.CQRS.Queries.GetAllTenants
{
    public class GetAllTenantQueryHandler : IRequestHandler<GetAllTenantQuery, ResultT<IReadOnlyList<GetTenantDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAllTenantQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<ResultT<IReadOnlyList<GetTenantDto>>> Handle(GetAllTenantQuery request, CancellationToken cancellationToken)
        {
            var allTenant = await _unitOfWork.TenantReposatory.GetAsEnumerable();

            var tenants = allTenant.Select(x=>new GetTenantDto()
            {
               PublicId = x.PublicId,
               Name = x.Name,
               Code = x.Code,
               LogoUrl =x.LogoUrl!,
               IsActive = x.IsActive,
            });

            return ResultT<IReadOnlyList<GetTenantDto>>.Success(tenants.ToList());
        }
    }
}
