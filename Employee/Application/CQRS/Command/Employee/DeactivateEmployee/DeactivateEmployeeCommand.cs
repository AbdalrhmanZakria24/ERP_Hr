namespace Employee.Application.CQRS.Command.Employee.DeactivateEmployee
{
    public sealed record DeactivateEmployeeCommand(Guid EmployeeId) : IRequest<ResultT<Guid>>;
}
    