namespace Employee.Application.CQRS.Command.Employee.ActiveEmployee
{
    public sealed record ActiveEmployeeCommand(Guid EmployeeId) : IRequest<ResultT<Guid>>;
}
