using Azure.Core;

namespace Employee.Application.CQRS.Command.Employee.UpdateEmployee
{
    public class UpdateEmployeeCommandHandler : IRequestHandler<UpdateEmployeeCommand, ResultT<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public UpdateEmployeeCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }
        public async Task<ResultT<Guid>> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
        {
            var tenantId = _currentUser.TenantId;

            var employee = await _unitOfWork.Employeereposatory
                .GetOne(c => c.PublicId == request.EmployeeId && c.TenantId == tenantId);

            if (employee is null)
                return ResultT<Guid>.Failure(new Error("Employee.NotFound", "Employee not found", ErrorType.NotFound));

            if (!string.IsNullOrEmpty(request.FirstName))
                employee!.ChangeFirstname(request.FirstName);

            if (!string.IsNullOrEmpty(request.MiddleName))
                employee!.ChangeMiddleName(request.MiddleName);

            if (!string.IsNullOrEmpty(request.LastName))
                employee!.ChangeLastName(request.LastName);

            if (!string.IsNullOrEmpty(request.PhoneNumber))
                employee!.ChangePhone(request.PhoneNumber);

            if (!string.IsNullOrEmpty(request.Email))
                employee!.ChangeEmail(request.Email);

            if (!string.IsNullOrEmpty(request.NationalId))
                employee!.ChangeNationalId(request.NationalId);

            if (request.Gender is not null)
                employee!.ChangeGender(request.Gender.Value);

            if (request.EmploymentType is not null)
                employee!.ChangeEmploymentType(request.EmploymentType.Value);

            if (request.BirthDate is not null)
                employee.ChangeBirthData(request.BirthDate.Value);

            if (request.DepartmentId is not null)
            {
                var debartment = await _unitOfWork.Departmentreposatory
              .GetOne(c => c.PublicId == request.DepartmentId && c.TenantId == tenantId);

                if (debartment is null)
                    return ResultT<Guid>.Failure(
                        new Error("Department.NotFound",
                        "Department not found",
                        ErrorType.NotFound));

                employee!.ChangeDepartment(debartment.Id);
            }

            if (request.PositionId is not null)
            {
                var position = await _unitOfWork.Positionreposatory
              .GetOne(c => c.PublicId == request.PositionId && c.TenantId == tenantId);

                if (position is null)
                    return ResultT<Guid>.Failure(
                        new Error("Position.NotFound",
                        "Position not found",
                        ErrorType.NotFound));

                employee!.ChangePosition(position.Id);
            }

            if (request.BranchId is not null)
            {
                var branch = await _unitOfWork.Branchreposatory
              .GetOne(c => c.PublicId == request.BranchId && c.TenantId == tenantId);


                if (branch is null)
                    return ResultT<Guid>.Failure(
                        new Error("Branch.NotFound",
                        "Branch not found",
                        ErrorType.NotFound));

                employee!.ChangeBranch(branch.Id);
            }


            if (request.EmployeeStatus is not null)
            {
                switch (request.EmployeeStatus)
                {
                    case EmployeeStatus.Active:
                        employee.Activate();
                        break;

                    case EmployeeStatus.Suspended:
                        employee.Suspend();
                        break;

                    case EmployeeStatus.Resigned:
                        employee.Resign();
                        break;
                }
            }

            _unitOfWork.Employeereposatory.Update(employee!);

            await _unitOfWork.CommmiteAsync();

            return ResultT<Guid>.Success(employee!.PublicId);
        }
    }
}
