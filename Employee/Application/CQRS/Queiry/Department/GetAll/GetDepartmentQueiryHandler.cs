using Employee.Application.DTO.Department;

namespace Employee.Application.CQRS.Queiry.Department.GetAll
{
    public class GetPositionQueiryHandler : IRequestHandler<GetDepartmentQueiry, ResultT<IList<GetDepartmentDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public GetPositionQueiryHandler(IUnitOfWork unitOfWork,ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }
        public async Task<ResultT<IList<GetDepartmentDto>>> Handle(GetDepartmentQueiry request, CancellationToken cancellationToken)
        {
            var tenantId = _currentUser.TenantId;

            var debrtments = await _unitOfWork.Departmentreposatory
                .GetAsEnumerable(x=>x.TenantId == tenantId);

            var listdepartment = debrtments.Adapt<IList<GetDepartmentDto>>();

            return ResultT<IList<GetDepartmentDto>>.Success(listdepartment);
        }
    }
}
