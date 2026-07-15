namespace TenantServisce.Application.CQRS.Commend.DeleteTenant
{
    public class DeleteTenantCommandHandler : IRequestHandler<DeleteTenantCommand, ResultT<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteTenantCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ResultT<Guid>> Handle(DeleteTenantCommand request, CancellationToken cancellationToken)
        {
            var tenant = await _unitOfWork.TenantReposatory
                .GetOneAsync(x=>x.PublicId == request.TenantId);

            if (tenant is null)
                return ResultT<Guid>.Failure(Error.NotFound);

            tenant.Disable();

            await _unitOfWork.Commitasync();

            return ResultT<Guid>.Success(tenant.PublicId);
        }
    }
}
