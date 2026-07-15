namespace Employee.Application.CQRS.Command.Department.DeactivateDepartment
{
    public sealed record DeactivateDepartmentCommand(Guid DepartmentId) : IRequest<ResultT<Guid>>;
}
    