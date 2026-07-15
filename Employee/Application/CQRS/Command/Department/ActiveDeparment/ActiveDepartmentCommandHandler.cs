namespace Employee.Application.CQRS.Command.Department.ActiveDeparment
{
    public class ActiveDepartmentCommandHandler : IRequestHandler<ActiveDepartmentCommand, ResultT<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _userService;

        public ActiveDepartmentCommandHandler(IUnitOfWork unitOfWork,ICurrentUserService userService)
        {
            _unitOfWork = unitOfWork;
            _userService = userService;
        }
        public async Task<ResultT<Guid>> Handle(ActiveDepartmentCommand request, CancellationToken cancellationToken)
        {
            var tenantId = _userService.TenantId;

            var department = await _unitOfWork.Departmentreposatory
                .GetOne(c=>c.PublicId == request.departmentId && c.TenantId == tenantId);

            if (department is null)
                return ResultT<Guid>.Failure(new Error("AcitveDepartment.notFound", "Department is not found", ErrorType.NotFound));

            if (department.IsActive)
                return ResultT<Guid>.Success(department.PublicId);

            department.Activate();

            await _unitOfWork.CommmiteAsync();

            return ResultT<Guid>.Success(department.PublicId);

        }
    }
}
