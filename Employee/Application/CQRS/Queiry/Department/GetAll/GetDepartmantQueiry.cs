namespace Employee.Application.CQRS.Queiry.Department.GetAll
{
    public class GetDepartmentQueiry() : IRequest<ResultT<IList<GetDepartmentDto>>>;
}
