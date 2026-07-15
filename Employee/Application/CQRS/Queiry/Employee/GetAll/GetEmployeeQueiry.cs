
namespace Employee.Application.CQRS.Queiry.Employee.GetAll
{
    public sealed record GetEmployeeQueiry() : IRequest<ResultT<IList<GetEmployeeDto>>>;
}
