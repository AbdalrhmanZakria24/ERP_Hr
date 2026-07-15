namespace Employee.Application.CQRS.Command.Employee.CreateEmplyee
{
    public sealed record CreateEmployeeCommand(string FirstName,
        string MiddleName,
        string LastName,
        string Email,
        string PhoneNumber,
        string NationalId,
        DateOnly BirthDate,
        Gender Gender,
        EmploymentType EmploymentType,
        Guid DepartmentId,
        Guid PositionId,
        Guid BranchId) : IRequest<ResultT<Guid>>;
}
