namespace Employee.Application.CQRS.Command.Employee.CreateEmplyee
{
    public class CreateEmployeeCommandHandler : IRequestHandler<CreateEmployeeCommand, ResultT<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public CreateEmployeeCommandHandler(IUnitOfWork unitOfWork,ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }
        public async Task<ResultT<Guid>> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
        {
            var tenantId = _currentUser.TenantId;

            var checkEmp = await _unitOfWork.Employeereposatory
                .GetOne(c=>c.NationalId == request.NationalId && c.TenantId == tenantId && !c.IsDeleted);

            if (checkEmp is not null)
                return ResultT<Guid>
                    .Failure(new Error("Employee.AlredyExit", "Employee alredy exit", ErrorType.Conflict));

            var debartment = await _unitOfWork.Departmentreposatory
                .GetOne(c => c.PublicId == request.DepartmentId && c.TenantId == tenantId);

            var branch = await _unitOfWork.Branchreposatory
                .GetOne(c => c.PublicId == request.BranchId && c.TenantId == tenantId);

            var position = await _unitOfWork.Positionreposatory
                .GetOne(c => c.PublicId == request.PositionId && c.TenantId == tenantId);

            if (debartment is null)
                return ResultT<Guid>.Failure(
                    new Error("Department.NotFound",
                    "Department not found",
                    ErrorType.NotFound));

            if (position is null)
                return ResultT<Guid>.Failure(
                    new Error("Position.NotFound",
                    "Position not found",
                    ErrorType.NotFound));

            if (branch is null)
                return ResultT<Guid>.Failure(
                    new Error("Branch.NotFound",
                    "Branch not found",
                    ErrorType.NotFound));

            var newEmployee = new Domain.Entities.Employee(request.FirstName,
                request.MiddleName,request.LastName,request.Email,request.PhoneNumber,
                request.NationalId,request.BirthDate,request.Gender,debartment.Id,
                position.Id,branch.Id,request.EmploymentType,tenantId);

            await _unitOfWork.Employeereposatory.Create(newEmployee);

            await _unitOfWork.CommmiteAsync();

            return ResultT<Guid>.Success(newEmployee.PublicId);
        }
    }
}
