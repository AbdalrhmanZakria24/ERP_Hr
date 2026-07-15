using Microsoft.AspNetCore.Mvc;

namespace Employee.Application.CQRS.Queiry.Employee.GetAll
{
    public class GetEmployeeQueiryHandler : IRequestHandler<GetEmployeeQueiry, ResultT<IList<GetEmployeeDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public GetEmployeeQueiryHandler(IUnitOfWork unitOfWork,ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }
        public async Task<ResultT<IList<GetEmployeeDto>>> Handle(GetEmployeeQueiry request, CancellationToken cancellationToken)
        {
           var tenantId = _currentUser.TenantId;

            var employee = await _unitOfWork.Employeereposatory
                .GetAsEnumerable(c=>c.TenantId == tenantId);

            var ListEmployee = employee.Adapt<IList<GetEmployeeDto>>();

            return ResultT<IList<GetEmployeeDto>>.Success(ListEmployee);
        }
    }
}
