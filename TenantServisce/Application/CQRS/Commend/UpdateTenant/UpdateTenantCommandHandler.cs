namespace TenantServisce.Application.CQRS.Commend.UpdateTenant
{
    public class UpdateTenantCommandHandler : IRequestHandler<UpdateTenantCommand, ResultT<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateTenantCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<ResultT<Guid>> Handle(UpdateTenantCommand request, CancellationToken cancellationToken)
        {
            var tenant = await _unitOfWork.TenantReposatory
                .GetOneAsync(x=>x.PublicId==request.tenantId);

            if(tenant is null)
                return ResultT<Guid>.Failure(Error.NotFound);

            tenant.Update(request.Name, request.Code, request.LogoUrl);

            await _unitOfWork.Commitasync();

            return ResultT<Guid>.Success(tenant.PublicId);

        }
    }
}
