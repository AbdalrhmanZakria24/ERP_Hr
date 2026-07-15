using Employee.Application.DTO.Employee;

namespace Employee.Application.CQRS.Queiry.Employee.GetOneQueiry
{
    public sealed record GetOneQueiry(Guid EmployeeId) : IRequest<ResultT<GetEmployeeDto>>;
}
