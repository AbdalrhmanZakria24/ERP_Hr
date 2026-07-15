namespace Employee.Application.CQRS.Queiry.Branch.GetOne
{
    public sealed record GetBranchQuery(Guid BranchId) : IRequest<ResultT<GetBranchDTO>>;
}
