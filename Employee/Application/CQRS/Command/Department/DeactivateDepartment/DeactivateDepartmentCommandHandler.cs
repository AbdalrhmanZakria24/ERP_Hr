namespace Employee.Application.CQRS.Command.Department.DeactivateDepartment
{
    public class DeactivateDepartmentCommandHandler : IRequestHandler<DeactivateDepartmentCommand, ResultT<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _userService;

        public DeactivateDepartmentCommandHandler(IUnitOfWork unitOfWork,ICurrentUserService userService)
        {
            _unitOfWork = unitOfWork;
            _userService = userService;
        }
        public async Task<ResultT<Guid>> Handle(DeactivateDepartmentCommand request, CancellationToken cancellationToken)
        {
            var tenantId = _userService.TenantId;

            var department = await _unitOfWork.Departmentreposatory
                .GetOne(c=>c.PublicId == request.DepartmentId && c.TenantId == tenantId);

            if (department is null)
                return ResultT<Guid>
                    .Failure(new Error("DeactivateDepartment.NotFound", "Department was not found", ErrorType.NotFound));

            if (!department.IsActive)
                return ResultT<Guid>.Failure(new Error("Department.AlreadyInactive","Department is already inactive.",ErrorType.Conflict));

            department.Deactivate();

            await _unitOfWork.CommmiteAsync();

            return ResultT<Guid>.Success(department.PublicId);

        }
    }
}
