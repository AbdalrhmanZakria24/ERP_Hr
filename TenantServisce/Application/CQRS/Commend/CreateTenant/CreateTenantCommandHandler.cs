using MediatR;
using Microsoft.AspNetCore.Identity;
namespace TenantServisce.Applications.CQRS.Commands.CreateTenant
{
    public class CreateTenantCommandHandler : IRequestHandler<CreateTenantCommend, ResultT<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateTenantCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<ResultT<Guid>> Handle(CreateTenantCommend request, CancellationToken cancellationToken)
        {
            var alltenant = await _unitOfWork.TenantReposatory.GetOneAsync(x=>x.Code == request.Code);

            if (alltenant is not null)
                return ResultT<Guid>.Failure(Error.AlreadyExist);

            var NewTenant = new Tenant(request.Name, request.Code, request.LogoUrl);

            await _unitOfWork.TenantReposatory.CteateAsync(NewTenant, cancellationToken);

            await _unitOfWork.Commitasync();
            
            return ResultT<Guid>.Success(NewTenant.PublicId);
        }
    }
}
