namespace Employee.Application.CQRS.Command.Department.ActiveDeparment
{
    public sealed record ActiveDepartmentCommand(Guid departmentId) : IRequest<ResultT<Guid>>;
}
