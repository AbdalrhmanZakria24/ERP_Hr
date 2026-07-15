namespace Employee.Application.CQRS.Command.Department.CreateDepartment
{
    public class CreateDepartmentCommandHandler : IRequestHandler<CreateDepartmentCommand, ResultT<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _userService;

        public CreateDepartmentCommandHandler(IUnitOfWork unitOfWork,ICurrentUserService userService)
        {
            _unitOfWork = unitOfWork;
            _userService = userService;
        }
       
        public async Task<ResultT<Guid>> Handle(CreateDepartmentCommand request, CancellationToken cancellationToken)
        {
            var tenantId = _userService.TenantId;

            var department = await _unitOfWork.Departmentreposatory
                .GetOne(c => c.Name.ToLower().Equals(request.name.ToLower()) && c.TenantId == tenantId);

            if (department is not null)
                return ResultT<Guid>.Failure(new Error("Department.AlreadyExists", "Department already exists", ErrorType.Conflict));

            var newDepartment = new Domain.Entities.Department(
                request.name.Trim(),
                request.description,
                tenantId);

            await _unitOfWork.Departmentreposatory.Create(newDepartment);

            await _unitOfWork.CommmiteAsync();

            return ResultT<Guid>.Success(newDepartment.PublicId);
        }
    }
}
