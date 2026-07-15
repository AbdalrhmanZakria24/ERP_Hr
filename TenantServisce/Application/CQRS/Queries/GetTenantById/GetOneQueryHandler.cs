namespace TenantServisce.Application.CQRS.Queries.GetTenantById
{
    public class GetOneQueryHandler : IRequestHandler<GetOneQuery, ResultT<GetTenantDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetOneQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<ResultT<GetTenantDto>> Handle(GetOneQuery request, CancellationToken cancellationToken)
        {
            var tenant = await _unitOfWork.TenantReposatory
                .GetOneAsync(x => x.PublicId == request.publicId);

            if (tenant is null)
                return ResultT<GetTenantDto>.Failure(Error.NotFound);

            var response = new GetTenantDto()
            {
                PublicId = tenant.PublicId,
                Name = tenant.Name,
                Code = tenant.Code,
                LogoUrl= tenant.LogoUrl!,
                IsActive = tenant.IsActive,
            };

            return ResultT<GetTenantDto>.Success(response);
        }
    }
}
