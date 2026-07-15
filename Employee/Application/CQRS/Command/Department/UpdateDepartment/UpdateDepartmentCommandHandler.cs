
namespace Employee.Application.CQRS.Command.Department.UpdateDepartment
{
    public class UpdateDepartmentCommandHandler : IRequestHandler<UpdateDepartmentCommand, ResultT<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _userService;

        public UpdateDepartmentCommandHandler(IUnitOfWork unitOfWork,ICurrentUserService userService)
        {
            _unitOfWork = unitOfWork;
            _userService = userService;
        }
        public async Task<ResultT<Guid>> Handle(UpdateDepartmentCommand request, CancellationToken cancellationToken)
        {
            var tenantId = _userService.TenantId;

            var department = await _unitOfWork.Departmentreposatory
                .GetOne(c=>c.PublicId == request.DepartmentId && c.TenantId == tenantId);

            if (department is null)
                return ResultT<Guid>
                    .Failure(new Error("UpdateDepartment.notValidTenantId", "Not Valid TenantId", ErrorType.NotFound));

            var exists = await _unitOfWork.Departmentreposatory
                .GetOne(
                c =>c.PublicId != request.DepartmentId &&
                c.TenantId == tenantId &&
                c.Name.ToLower() == request.name.ToLower());

            if (exists is not null)
            {
                return ResultT<Guid>.Failure(
                    new Error(
                        "Department.AlreadyExists",
                        "Department already exists",
                        ErrorType.Conflict));
            }

            department.Update(request.name, request.description);

            await _unitOfWork.CommmiteAsync();

            return ResultT<Guid>.Success(department.PublicId);

        }

       
    }
}
