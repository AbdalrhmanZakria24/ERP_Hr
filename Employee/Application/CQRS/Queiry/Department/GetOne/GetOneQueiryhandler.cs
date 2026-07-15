namespace Employee.Application.CQRS.Queiry.Department.GetOne
{
    public class GetOneQueiryhandler : IRequestHandler<GetOneQueiry, ResultT<GetDepartmentDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public GetOneQueiryhandler(IUnitOfWork unitOfWork,ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }
        public async Task<ResultT<GetDepartmentDto>> Handle(GetOneQueiry request, CancellationToken cancellationToken)
        {
            var tenantId = _currentUser.TenantId;

            var Department = await _unitOfWork.Departmentreposatory
                .GetOne(x=>x.PublicId == request.DepartmentId &&
                x.TenantId == tenantId);

            if (Department is null)   
                return ResultT<GetDepartmentDto>
                    .Failure(new Error("Department.NotFound", "Department not found", ErrorType.NotFound));

            var respone = Department.Adapt<GetDepartmentDto>();

            return ResultT<GetDepartmentDto>.Success(respone);
        }
    }
}
