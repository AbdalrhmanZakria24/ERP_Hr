namespace Employee.Application.CQRS.Command.Employee.UpdateEmployee
{
    public sealed record UpdateEmployeeCommand(Guid EmployeeId,
        string? FirstName,
        string? MiddleName,
        string? LastName,
        string? Email,
        string? PhoneNumber,
        string?   NationalId,
        DateOnly? BirthDate,
        Gender? Gender,
        EmploymentType? EmploymentType,
        EmployeeStatus? EmployeeStatus,
        Guid? DepartmentId,
        Guid? PositionId,
        Guid? BranchId) : IRequest<ResultT<Guid>>;
}
