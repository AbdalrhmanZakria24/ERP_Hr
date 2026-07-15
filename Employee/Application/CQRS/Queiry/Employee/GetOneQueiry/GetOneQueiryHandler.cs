namespace Employee.Application.CQRS.Queiry.Employee.GetOneQueiry
{
    public class GetOneQueiryHandler : IRequestHandler<GetOneQueiry, ResultT<GetEmployeeDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public GetOneQueiryHandler(IUnitOfWork  unitOfWork,ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }
        public async Task<ResultT<GetEmployeeDto>> Handle(GetOneQueiry request, CancellationToken cancellationToken)
        {
            var tenantId = _currentUser.TenantId;

            var embloyee = await _unitOfWork.Employeereposatory
                .GetOne(x=>x.PublicId == request.EmployeeId && x.TenantId == tenantId);

            if (embloyee is null)
                return ResultT<GetEmployeeDto>.Failure(new Error("GetEmployee.NotFound", "Employee not found", ErrorType.NotFound));

            var EmployeeDto = embloyee.Adapt<GetEmployeeDto>();

            return ResultT<GetEmployeeDto>.Success(EmployeeDto);
        }
    }
}
