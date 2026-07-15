namespace Employee.Application.CQRS.Queiry.Department.GetOne
{
    public sealed record GetOneQueiry(Guid DepartmentId) : IRequest<ResultT<GetDepartmentDto>>;
}
