namespace Employee.Application.CQRS.Command.Employee.DeactivateEmployee
{
    public class DeactivateEmployeeCommandHandler : IRequestHandler<DeactivateEmployeeCommand, ResultT<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _userService;

        public DeactivateEmployeeCommandHandler(IUnitOfWork unitOfWork,ICurrentUserService userService)
        {
            _unitOfWork = unitOfWork;
            _userService = userService;
        }
        public async Task<ResultT<Guid>> Handle(DeactivateEmployeeCommand request, CancellationToken cancellationToken)
        {
            var tenantId = _userService.TenantId;

            var Employee = await _unitOfWork.Employeereposatory
                .GetOne(c=>c.PublicId == request.EmployeeId && c.TenantId == tenantId);

            if (Employee is null)
                return ResultT<Guid>
                    .Failure(new Error("DeactivateEmployee.NotFound", "Employee was not found", ErrorType.NotFound));

            if (Employee.IsDeleted)
                return ResultT<Guid>.Success(Employee.PublicId);

            Employee.Delete();

            await _unitOfWork.CommmiteAsync();

            return ResultT<Guid>.Success(Employee.PublicId);

        }
    }
}
